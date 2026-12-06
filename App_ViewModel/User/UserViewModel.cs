
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using App_Model;
using App_ViewModel.Infrastructure;
using CommunityToolkit.Mvvm.Input;
using Essence;
using Shared;

namespace App_ViewModel.User
{
    /// <summary>
    /// Управляет состоянием пользовательского режима,
    /// командами и взаимодействием с бизнес-логикой.
    /// </summary>
    public class UserViewModel : ViewModel
    {
        private readonly IUserLogic _logic;

        private AthleteInputDto _newAthlete = new()
        {
            Gender = 0,
            TrainingType = 1
        };

        private AthleteDto? _selectedAthlete;
        private TrainerDto? _selectedTrainer;
        private TrainerMatchDto? _selectedMatch;

        private string _personalTraining = string.Empty;
        private string _message = string.Empty;

        public BindingList<AthleteDto> Athletes { get; } = new();

        public BindingList<TrainerDto> Trainers { get; } = new();

        public BindingList<TrainerRatingDto> Rating { get; } = new();

        public BindingList<TrainerMatchDto> FilteredTrainers { get; } = new();

        public AthleteInputDto NewAthlete
        {
            get => _newAthlete;
            private set => SetProperty(ref _newAthlete, value);
        }

        public AthleteDto? SelectedAthlete
        {
            get => _selectedAthlete;
            set
            {
                if (SetProperty(ref _selectedAthlete, value))
                {
                    ClearPersonalResults();
                }
            }
        }

        public TrainerDto? SelectedTrainer
        {
            get => _selectedTrainer;
            set => SetProperty(ref _selectedTrainer, value);
        }

        public TrainerMatchDto? SelectedMatch
        {
            get => _selectedMatch;
            set => SetProperty(ref _selectedMatch, value);
        }

        public string PersonalTraining
        {
            get => _personalTraining;
            private set => SetProperty(ref _personalTraining, value);
        }

        public string Message
        {
            get => _message;
            private set => SetProperty(ref _message, value);
        }

        public RelayCommand AddAthleteCommand { get; }

        public RelayCommand RegisterAthleteCommand { get; }

        public RelayCommand RefreshCommand { get; }

        public RelayCommand RefreshRatingCommand { get; }

        public RelayCommand PersonalTrainingCommand { get; }

        public RelayCommand FilterTrainersCommand { get; }

        public RelayCommand SignUpFromFilterCommand { get; }

        public RelayCommand CloseCommand { get; }

        /// <summary>
        /// Получает бизнес-логику и создаёт команды
        /// пользовательского режима.
        /// </summary>
        public UserViewModel(IUserLogic logic)
        {
            _logic = logic
                ?? throw new ArgumentNullException(nameof(logic));

            AddAthleteCommand =
                new RelayCommand(() => Run(AddAthlete));

            RegisterAthleteCommand =
                new RelayCommand(() => Run(RegisterAthlete));

            RefreshCommand =
                new RelayCommand(() => Run(Refresh));

            RefreshRatingCommand =
                new RelayCommand(() => Run(RefreshRating));

            PersonalTrainingCommand =
                new RelayCommand(() => Run(CreatePersonalTraining));

            FilterTrainersCommand =
                new RelayCommand(() => Run(FilterTrainers));

            SignUpFromFilterCommand =
                new RelayCommand(() => Run(SignUpFromFilter));

            CloseCommand =
                new RelayCommand(RequestClose);
        }

        /// <summary>
        /// Загружает данные до создания представления
        /// и сообщает менеджеру о готовности.
        /// </summary>
        public override void Initialize(Action onReady)
        {
            Run(RefreshAll);

            onReady();
        }

        /// <summary>
        /// Выполняет операцию и обрабатывает возникающие ошибки.
        /// </summary>
        private void Run(Action operation)
        {
            Message = string.Empty;

            try
            {
                operation();
            }
            catch (Exception ex)
            {
                Message = $"Ошибка: {ex.Message}";
            }
        }

        /// <summary>
        /// Добавляет спортсмена через существующую бизнес-логику.
        /// </summary>
        private void AddAthlete()
        {
            AthleteInputDto dto = NewAthlete;

            if (dto.Gender is < 0 or > 1)
            {
                throw new ArgumentException(
                    "Выберите пол спортсмена.");
            }

            if (dto.TrainingType is < 0 or > 5)
            {
                throw new ArgumentException(
                    "Выберите тип тренировки.");
            }

            Athlete athlete = _logic.AddAthlete(
                dto.FullName,
                (Gendre)dto.Gender,
                (TrainingType)dto.TrainingType,
                dto.Age,
                dto.Height,
                dto.Weight);

            RefreshAll();

            SelectedAthlete = Athletes.FirstOrDefault(
                a => a.Id == athlete.Id);

            NewAthlete = new AthleteInputDto
            {
                Gender = 0,
                TrainingType = 1
            };

            Message = "Спортсмен успешно добавлен.";
        }

        /// <summary>
        /// Регистрирует выбранного спортсмена
        /// у выбранного тренера.
        /// </summary>
        private void RegisterAthlete()
        {
            Athlete athlete = GetSelectedAthlete();

            if (SelectedTrainer == null)
            {
                throw new ArgumentException(
                    "Выберите тренера из списка.");
            }

            Trainer trainer = GetTrainer(SelectedTrainer.Id);

            if (!_logic.Registration(trainer, athlete))
            {
                throw new InvalidOperationException(
                    "Не удалось записать спортсмена. " +
                    "Возможно, он уже закреплён за этим тренером.");
            }

            RefreshAll();

            Message =
                $"Спортсмен {athlete.FullName} " +
                $"успешно записан к тренеру {trainer.FullName}.";
        }

        /// <summary>
        /// Обновляет данные пользовательского режима.
        /// </summary>
        private void Refresh()
        {
            RefreshAll();

            Message = "Данные успешно обновлены.";
        }

        /// <summary>
        /// Получает актуальные данные модели и синхронизирует DTO.
        /// </summary>
        private void RefreshAll()
        {
            int? athleteId = SelectedAthlete?.Id;
            int? trainerId = SelectedTrainer?.Id;

            List<TrainerRatingDto> rating = _logic.RateTrainers()
                .Select((trainer, index) => new TrainerRatingDto
                {
                    Position = index + 1,
                    Trainer = MapTrainer(trainer),
                    AthleteCount = trainer.Athlete?.Count ?? 0
                })
                .ToList();

            List<AthleteDto> athletes = _logic.BD_Athlete
                .Select(MapAthlete)
                .ToList();

            List<TrainerDto> trainers = _logic.BD_Trainer
                .Select(MapTrainer)
                .ToList();

            SelectedAthlete = null;
            SelectedTrainer = null;

            ClearPersonalResults();

            ReplaceItems(Athletes, athletes);
            ReplaceItems(Trainers, trainers);
            ReplaceItems(Rating, rating);

            SelectedAthlete = Athletes.FirstOrDefault(
                a => a.Id == athleteId);

            SelectedTrainer = Trainers.FirstOrDefault(
                t => t.Id == trainerId);
        }

        /// <summary>
        /// Обновляет рейтинг тренеров через бизнес-логику.
        /// </summary>
        private void RefreshRating()
        {
            RefreshAll();

            Message = "Рейтинг тренеров обновлён.";
        }

        /// <summary>
        /// Получает персональную программу тренировок
        /// для выбранного спортсмена.
        /// </summary>
        private void CreatePersonalTraining()
        {
            Athlete athlete = GetSelectedAthlete();

            string result = _logic.PersonalTraining(athlete);

            RefreshAll();

            PersonalTraining = result;

            Message = "Персональная программа сформирована.";
        }

        /// <summary>
        /// Получает список подходящих тренеров
        /// для выбранного спортсмена.
        /// </summary>
        private void FilterTrainers()
        {
            Athlete athlete = GetSelectedAthlete();

            List<TrainerMatchDto> matches = BuildMatches(athlete);

            RefreshAll();

            ReplaceItems(FilteredTrainers, matches);

            Message = matches.Count == 0
                ? "Подходящие тренеры не найдены."
                : $"Найдено подходящих тренеров: {matches.Count}.";
        }

        /// <summary>
        /// Формирует DTO результатов подбора тренеров.
        /// </summary>
        private List<TrainerMatchDto> BuildMatches(Athlete athlete)
        {
            return _logic.PersonalFilterTrainers(athlete)
                .Select(trainer => new TrainerMatchDto
                {
                    Trainer = MapTrainer(trainer),

                    MatchPercentage =
                        _logic.CalculateMatchPercentage(
                            trainer, athlete),

                    AthleteCount =
                        trainer.Athlete?.Count ?? 0
                })
                .ToList();
        }

        /// <summary>
        /// Регистрирует спортсмена у тренера,
        /// выбранного из результатов подбора.
        /// </summary>
        private void SignUpFromFilter()
        {
            Athlete athlete = GetSelectedAthlete();

            if (SelectedMatch == null)
            {
                throw new ArgumentException(
                    "Выберите тренера из результатов подбора.");
            }

            Trainer trainer = GetTrainer(
                SelectedMatch.Trainer.Id);

            if (!_logic.Registration(trainer, athlete))
            {
                throw new InvalidOperationException(
                    "Не удалось записаться. Возможно, спортсмен " +
                    "уже закреплён за этим тренером.");
            }

            int matchPercentage =
                _logic.CalculateMatchPercentage(
                    trainer, athlete);

            RefreshAll();

            List<TrainerMatchDto> matches =
                BuildMatches(GetSelectedAthlete());

            ReplaceItems(FilteredTrainers, matches);

            Message =
                $"Спортсмен {athlete.FullName} записан " +
                $"к тренеру {trainer.FullName}. " +
                $"Совместимость: {matchPercentage}%.";
        }

        /// <summary>
        /// Получает актуальную сущность спортсмена
        /// по идентификатору выбранного DTO.
        /// </summary>
        private Athlete GetSelectedAthlete()
        {
            if (SelectedAthlete == null)
            {
                throw new ArgumentException(
                    "Выберите спортсмена из списка.");
            }

            int id = SelectedAthlete.Id;

            return _logic.BD_Athlete
                .FirstOrDefault(a => a.Id == id)
                ?? throw new InvalidOperationException(
                    "Спортсмен не найден.");
        }

        /// <summary>
        /// Получает актуальную сущность тренера по идентификатору.
        /// </summary>
        private Trainer GetTrainer(int id)
        {
            return _logic.CheckTrainer(id)
                ?? throw new InvalidOperationException(
                    "Тренер не найден.");
        }

        /// <summary>
        /// Очищает результаты, связанные с предыдущим спортсменом.
        /// </summary>
        private void ClearPersonalResults()
        {
            SelectedMatch = null;

            FilteredTrainers.Clear();

            PersonalTraining = string.Empty;
        }

        /// <summary>
        /// Обновляет содержимое коллекции с уведомлениями.
        /// </summary>
        private static void ReplaceItems<T>(
            BindingList<T> collection,
            IEnumerable<T> items)
        {
            collection.Clear();

            foreach (T item in items)
            {
                collection.Add(item);
            }
        }

        /// <summary>
        /// Преобразует сущность спортсмена в DTO представления.
        /// </summary>
        private static AthleteDto MapAthlete(Athlete athlete)
        {
            return new AthleteDto
            {
                Id = athlete.Id,
                FullName = athlete.FullName,
                Gender = (int)athlete.Gendre,
                TrainingType = (int)athlete.TrainingType,
                Age = athlete.Age,
                Height = athlete.Height,
                Weight = athlete.Weight,

                TrainerId = athlete.trainer?.Id,

                TrainerName =
                    athlete.trainer?.FullName ?? string.Empty,

                PersonalTrainingType =
                    athlete.TypePersonalTraining.HasValue
                        ? (int)athlete.TypePersonalTraining.Value
                        : null
            };
        }

        /// <summary>
        /// Преобразует сущность тренера в DTO представления.
        /// </summary>
        private static TrainerDto MapTrainer(Trainer trainer)
        {
            return new TrainerDto
            {
                Id = trainer.Id,
                FullName = trainer.FullName,
                Gender = (int)trainer.Gendre,
                TrainingType = (int)trainer.TrainingType,
                Age = trainer.Age,
                WorkExperience = trainer.WorkExperience,
                Rating = trainer.Rating,

                Athletes = trainer.Athlete?
                    .Select(athlete => new AthleteSummaryDto
                    {
                        Id = athlete.Id,
                        FullName = athlete.FullName
                    })
                    .ToList()
                    ?? new List<AthleteSummaryDto>()
            };
        }
    }
}
