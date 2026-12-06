
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using App_Model;
using App_ViewModel.Infrastructure;
using CommunityToolkit.Mvvm.Input;
using Essence;
using Shared;

namespace App_ViewModel.Employee
{
    /// <summary>
    /// Управляет состоянием режима сотрудника,
    /// командами и взаимодействием с бизнес-логикой.
    /// </summary>
    public class EmployeeViewModel : ViewModel
    {
        private readonly IEmployeeLogic _logic;
        private readonly IViewModelManager _manager;

        private TrainerDto? _selectedTrainer;
        private AthleteDto? _selectedAthlete;

        private string _message = string.Empty;

        public BindingList<TrainerDto> Trainers { get; } = new();

        public BindingList<AthleteDto> Athletes { get; } = new();

        public TrainerDto? SelectedTrainer
        {
            get => _selectedTrainer;
            set => SetProperty(ref _selectedTrainer, value);
        }

        public AthleteDto? SelectedAthlete
        {
            get => _selectedAthlete;
            set => SetProperty(ref _selectedAthlete, value);
        }

        public string Message
        {
            get => _message;
            private set => SetProperty(ref _message, value);
        }

        public RelayCommand AddTrainerCommand { get; }

        public RelayCommand AddAthleteCommand { get; }

        public RelayCommand EditTrainerCommand { get; }

        public RelayCommand EditAthleteCommand { get; }

        public RelayCommand DeleteTrainerCommand { get; }

        public RelayCommand DeleteAthleteCommand { get; }

        public RelayCommand AttachAthleteCommand { get; }

        public RelayCommand DetachAthleteCommand { get; }

        public RelayCommand RefreshCommand { get; }

        public RelayCommand CloseCommand { get; }

        /// <summary>
        /// Получает необходимые зависимости
        /// и создаёт команды режима сотрудника.
        /// </summary>
        public EmployeeViewModel(
            IEmployeeLogic logic,
            IViewModelManager manager)
        {
            _logic = logic
                ?? throw new ArgumentNullException(nameof(logic));

            _manager = manager
                ?? throw new ArgumentNullException(nameof(manager));

            AddTrainerCommand =
                new RelayCommand(() => Run(AddTrainer));

            AddAthleteCommand =
                new RelayCommand(() => Run(AddAthlete));

            EditTrainerCommand =
                new RelayCommand(() => Run(EditTrainer));

            EditAthleteCommand =
                new RelayCommand(() => Run(EditAthlete));

            DeleteTrainerCommand =
                new RelayCommand(() => Run(DeleteTrainer));

            DeleteAthleteCommand =
                new RelayCommand(() => Run(DeleteAthlete));

            AttachAthleteCommand =
                new RelayCommand(() => Run(AttachAthlete));

            DetachAthleteCommand =
                new RelayCommand(() => Run(DetachAthlete));

            RefreshCommand =
                new RelayCommand(() => Run(Refresh));

            CloseCommand =
                new RelayCommand(RequestClose);
        }

        /// <summary>
        /// Загружает данные до создания представления.
        /// </summary>
        public override void Initialize(Action onReady)
        {
            Run(RefreshData);

            onReady();
        }

        /// <summary>
        /// Выполняет операцию и обрабатывает ошибки.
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
        /// Открывает диалог добавления тренера.
        /// </summary>
        private void AddTrainer()
        {
            OpenTrainerEditor(null);
        }

        /// <summary>
        /// Открывает диалог добавления спортсмена.
        /// </summary>
        private void AddAthlete()
        {
            OpenAthleteEditor(null);
        }

        /// <summary>
        /// Открывает диалог редактирования выбранного тренера.
        /// </summary>
        private void EditTrainer()
        {
            TrainerDto trainer = SelectedTrainer
                ?? throw new ArgumentException(
                    "Выберите тренера.");

            OpenTrainerEditor(trainer);
        }

        /// <summary>
        /// Открывает диалог редактирования выбранного спортсмена.
        /// </summary>
        private void EditAthlete()
        {
            AthleteDto athlete = SelectedAthlete
                ?? throw new ArgumentException(
                    "Выберите спортсмена.");

            OpenAthleteEditor(athlete);
        }

        /// <summary>
        /// Создаёт ViewModel диалога тренера
        /// и обновляет данные после успешного сохранения.
        /// </summary>
        private void OpenTrainerEditor(TrainerDto? trainer)
        {
            TrainerEditViewModel? editor = null;

            _manager.CreateViewModel<TrainerEditViewModel>(
                () => editor = new TrainerEditViewModel(
                    _logic, trainer));

            if (editor?.Saved == true)
            {
                RefreshData();

                Message = trainer == null
                    ? "Тренер успешно добавлен."
                    : "Данные тренера успешно обновлены.";
            }
        }

        /// <summary>
        /// Создаёт ViewModel диалога спортсмена
        /// и обновляет данные после успешного сохранения.
        /// </summary>
        private void OpenAthleteEditor(AthleteDto? athlete)
        {
            AthleteEditViewModel? editor = null;

            _manager.CreateViewModel<AthleteEditViewModel>(
                () => editor = new AthleteEditViewModel(
                    _logic, athlete));

            if (editor?.Saved == true)
            {
                RefreshData();

                Message = athlete == null
                    ? "Спортсмен успешно добавлен."
                    : "Данные спортсмена успешно обновлены.";
            }
        }

        /// <summary>
        /// Удаляет выбранного тренера.
        /// </summary>
        private void DeleteTrainer()
        {
            TrainerDto trainer = SelectedTrainer
                ?? throw new ArgumentException(
                    "Выберите тренера.");

            if (_logic.RemoveTrainer(trainer.Id) != true)
            {
                throw new InvalidOperationException(
                    "Тренер не найден.");
            }

            RefreshData();

            Message = "Тренер успешно удалён.";
        }

        /// <summary>
        /// Удаляет выбранного спортсмена.
        /// </summary>
        private void DeleteAthlete()
        {
            AthleteDto athlete = SelectedAthlete
                ?? throw new ArgumentException(
                    "Выберите спортсмена.");

            if (_logic.RemoveAthlete(athlete.Id) != true)
            {
                throw new InvalidOperationException(
                    "Спортсмен не найден.");
            }

            RefreshData();

            Message = "Спортсмен успешно удалён.";
        }

        /// <summary>
        /// Прикрепляет выбранного спортсмена к тренеру.
        /// </summary>
        private void AttachAthlete()
        {
            Trainer trainer = GetSelectedTrainer();
            Athlete athlete = GetSelectedAthlete();

            if (!_logic.Registration(trainer, athlete))
            {
                throw new InvalidOperationException(
                    "Не удалось прикрепить спортсмена. " +
                    "Возможно, он уже закреплён за этим тренером.");
            }

            RefreshData();

            Message = "Спортсмен успешно прикреплён.";
        }

        /// <summary>
        /// Открепляет выбранного спортсмена от тренера.
        /// </summary>
        private void DetachAthlete()
        {
            Trainer trainer = GetSelectedTrainer();
            Athlete athlete = GetSelectedAthlete();

            if (athlete.trainer?.Id != trainer.Id)
            {
                throw new InvalidOperationException(
                    "Спортсмен не закреплён за этим тренером.");
            }

            Trainer? result = _logic.UpdateInfoTrainer(
                trainer.Id,
                null,
                null,
                null,
                null,
                null,
                new List<Athlete> { athlete },
                null);

            if (result == null)
            {
                throw new InvalidOperationException(
                    "Не удалось открепить спортсмена.");
            }

            RefreshData();

            Message = "Спортсмен успешно откреплён.";
        }

        /// <summary>
        /// Получает актуальную сущность выбранного тренера.
        /// </summary>
        private Trainer GetSelectedTrainer()
        {
            if (SelectedTrainer == null)
            {
                throw new ArgumentException(
                    "Выберите тренера.");
            }

            return _logic.CheckTrainer(SelectedTrainer.Id)
                ?? throw new InvalidOperationException(
                    "Тренер не найден.");
        }

        /// <summary>
        /// Получает актуальную сущность выбранного спортсмена.
        /// </summary>
        private Athlete GetSelectedAthlete()
        {
            if (SelectedAthlete == null)
            {
                throw new ArgumentException(
                    "Выберите спортсмена.");
            }

            return _logic.CheckAthlete(SelectedAthlete.Id)
                ?? throw new InvalidOperationException(
                    "Спортсмен не найден.");
        }

        /// <summary>
        /// Обновляет данные по запросу сотрудника.
        /// </summary>
        private void Refresh()
        {
            RefreshData();

            Message = "Данные успешно обновлены.";
        }

        /// <summary>
        /// Синхронизирует данные модели и коллекции DTO.
        /// </summary>
        private void RefreshData()
        {
            int? trainerId = SelectedTrainer?.Id;
            int? athleteId = SelectedAthlete?.Id;

            List<TrainerDto> trainers = _logic.BD_Trainer
                .Select(MapTrainer)
                .ToList();

            List<AthleteDto> athletes = _logic.BD_Athlete
                .Select(MapAthlete)
                .ToList();

            SelectedTrainer = null;
            SelectedAthlete = null;

            ReplaceItems(Trainers, trainers);
            ReplaceItems(Athletes, athletes);

            SelectedTrainer = Trainers.FirstOrDefault(
                t => t.Id == trainerId);

            SelectedAthlete = Athletes.FirstOrDefault(
                a => a.Id == athleteId);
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
        /// Преобразует сущность тренера в DTO.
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

        /// <summary>
        /// Преобразует сущность спортсмена в DTO.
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
    }
}
