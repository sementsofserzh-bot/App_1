
using System;
using App_Model;
using App_ViewModel.Infrastructure;
using CommunityToolkit.Mvvm.Input;
using Essence;
using Shared;

namespace App_ViewModel.Employee
{
    /// <summary>
    /// Управляет добавлением и редактированием спортсмена.
    /// </summary>
    public class AthleteEditViewModel : ViewModel
    {
        private readonly IAthleteEditLogic _logic;

        private readonly ITrainerCatalog _trainerCatalog;

        private readonly AthleteDto? _source;

        private string _message = string.Empty;

        public AthleteEditDto Data { get; } = new();

        public bool IsEdit => _source != null;

        public bool Saved { get; private set; }

        public string DialogTitle => IsEdit
            ? "Редактирование спортсмена"
            : "Добавление спортсмена";

        public string Message
        {
            get => _message;
            private set => SetProperty(ref _message, value);
        }

        public RelayCommand SaveCommand { get; }

        public RelayCommand CancelCommand { get; }

        /// <summary>
        /// Получает бизнес-логику и исходные данные спортсмена.
        /// </summary>
        public AthleteEditViewModel(
            IEmployeeLogic logic,
            AthleteDto? source)
        {
            ArgumentNullException.ThrowIfNull(logic);

            _logic = logic;

            _trainerCatalog = logic;

            _source = source;

            SaveCommand = new RelayCommand(Save);

            CancelCommand = new RelayCommand(RequestClose);
        }

        /// <summary>
        /// Подготавливает DTO спортсмена до создания окна.
        /// </summary>
        public override void Initialize(Action onReady)
        {
            Data.Id = _source?.Id ?? 0;
            Data.FullName = _source?.FullName ?? string.Empty;
            Data.Gender = _source?.Gender ?? 0;
            Data.TrainingType = _source?.TrainingType ?? 1;
            Data.Age = _source?.Age ?? 18;
            Data.Height = _source?.Height ?? 170;
            Data.Weight = _source?.Weight ?? 70;
            Data.TrainerId = _source?.TrainerId;

            Saved = false;

            Message = string.Empty;

            onReady();
        }

        /// <summary>
        /// Проверяет введённые данные и сохраняет спортсмена
        /// через существующую бизнес-логику.
        /// </summary>
        private void Save()
        {
            Message = string.Empty;

            try
            {
                string fullName = Data.FullName ?? string.Empty;

                if (string.IsNullOrWhiteSpace(fullName))
                {
                    throw new ArgumentException("Введите ФИО.");
                }

                if (Data.Gender is not int gender ||
                    gender is < 0 or > 1)
                {
                    throw new ArgumentException(
                        "Выберите пол спортсмена.");
                }

                if (Data.TrainingType is not int trainingType ||
                    trainingType is < 0 or > 5)
                {
                    throw new ArgumentException(
                        "Выберите тип тренировки.");
                }

                if (Data.Age is not int age)
                {
                    throw new ArgumentException(
                        "Введите возраст спортсмена.");
                }

                if (Data.Height is not int height)
                {
                    throw new ArgumentException(
                        "Введите рост спортсмена.");
                }

                if (Data.Weight is not int weight)
                {
                    throw new ArgumentException(
                        "Введите вес спортсмена.");
                }

                if (IsEdit)
                {
                    Trainer? trainer = null;

                    if (Data.TrainerId is int trainerId)
                    {
                        if (trainerId <= 0)
                        {
                            throw new ArgumentException(
                                "Некорректный ID тренера.");
                        }

                        trainer = _trainerCatalog.CheckTrainer(
                            trainerId);

                        if (trainer == null)
                        {
                            throw new ArgumentException(
                                "Тренер не найден.");
                        }
                    }

                    Athlete? result = _logic.UpdateInfoAthlete(
                        Data.Id,
                        fullName,
                        (Gendre)gender,
                        age,
                        height,
                        weight,
                        (TrainingType)trainingType,
                        trainer);

                    if (result == null)
                    {
                        throw new InvalidOperationException(
                            "Спортсмен не найден.");
                    }
                }
                else
                {
                    _logic.AddAthlete(
                        fullName,
                        (Gendre)gender,
                        (TrainingType)trainingType,
                        age,
                        height,
                        weight);
                }

                Saved = true;

                RequestClose();
            }
            catch (Exception ex)
            {
                Message = $"Ошибка: {ex.Message}";
            }
        }
    }
}
