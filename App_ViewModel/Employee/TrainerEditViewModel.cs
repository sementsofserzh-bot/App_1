
using System;
using App_Model;
using App_ViewModel.Infrastructure;
using CommunityToolkit.Mvvm.Input;
using Shared;

namespace App_ViewModel.Employee
{
    /// <summary>
    /// Управляет добавлением и редактированием тренера.
    /// </summary>
    public class TrainerEditViewModel : ViewModel
    {
        private readonly ITrainerEditLogic _logic;

        private readonly TrainerDto? _source;

        private string _message = string.Empty;

        public TrainerEditDto Data { get; } = new();

        public bool IsEdit => _source != null;

        public bool Saved { get; private set; }

        public string DialogTitle => IsEdit
            ? "Редактирование тренера"
            : "Добавление тренера";

        public string Message
        {
            get => _message;
            private set => SetProperty(ref _message, value);
        }

        public RelayCommand SaveCommand { get; }

        public RelayCommand CancelCommand { get; }

        /// <summary>
        /// Получает бизнес-логику и исходные данные тренера.
        /// </summary>
        public TrainerEditViewModel(
            ITrainerEditLogic logic,
            TrainerDto? source)
        {
            _logic = logic
                ?? throw new ArgumentNullException(nameof(logic));

            _source = source;

            SaveCommand = new RelayCommand(Save);

            CancelCommand = new RelayCommand(RequestClose);
        }

        /// <summary>
        /// Подготавливает данные до создания окна.
        /// </summary>
        public override void Initialize(Action onReady)
        {
            Data.Id = _source?.Id ?? 0;
            Data.FullName = _source?.FullName ?? string.Empty;
            Data.Gender = _source?.Gender ?? 0;
            Data.TrainingType = _source?.TrainingType ?? 1;
            Data.Age = _source?.Age ?? 18;
            Data.WorkExperience = _source?.WorkExperience ?? 0;

            Saved = false;

            Message = string.Empty;

            onReady();
        }

        /// <summary>
        /// Проверяет введённые данные и сохраняет тренера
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
                        "Выберите пол тренера.");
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
                        "Введите возраст тренера.");
                }

                if (Data.WorkExperience is not int experience)
                {
                    throw new ArgumentException(
                        "Введите стаж работы.");
                }

                if (IsEdit)
                {
                    var result = _logic.UpdateInfoTrainer(
                        Data.Id,
                        fullName,
                        (Gendre)gender,
                        (TrainingType)trainingType,
                        age,
                        experience,
                        null,
                        null);

                    if (result == null)
                    {
                        throw new InvalidOperationException(
                            "Тренер не найден.");
                    }
                }
                else
                {
                    _logic.AddTrainer(
                        fullName,
                        (Gendre)gender,
                        (TrainingType)trainingType,
                        age,
                        experience);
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
