
using App_ViewModel.Infrastructure;
using CommunityToolkit.Mvvm.Input;
using System;

namespace App_ViewModel.Main
{
    /// <summary>
    /// Управляет выбором режима приложения
    /// и авторизацией сотрудника.
    /// </summary>
    public class MainViewModel : ViewModel
    {
        private const string EmployeePassword = "1234";

        private readonly Action _openUser;
        private readonly Action _openEmployee;

        private string _password = string.Empty;
        private string _message = string.Empty;

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string Message
        {
            get => _message;
            private set => SetProperty(ref _message, value);
        }

        public RelayCommand OpenUserCommand { get; }

        public RelayCommand OpenEmployeeCommand { get; }

        public RelayCommand ExitCommand { get; }

        /// <summary>
        /// Получает делегаты открытия режимов приложения
        /// и создаёт команды главного меню.
        /// </summary>
        public MainViewModel(
            Action openUser,
            Action openEmployee)
        {
            _openUser = openUser
                ?? throw new ArgumentNullException(nameof(openUser));

            _openEmployee = openEmployee
                ?? throw new ArgumentNullException(nameof(openEmployee));

            OpenUserCommand = new RelayCommand(OpenUser);

            OpenEmployeeCommand = new RelayCommand(OpenEmployee);

            ExitCommand = new RelayCommand(RequestClose);
        }

        /// <summary>
        /// Инициализирует состояние главного меню.
        /// </summary>
        public override void Initialize(Action onReady)
        {
            Password = string.Empty;

            Message = string.Empty;

            onReady();
        }

        /// <summary>
        /// Запрашивает открытие пользовательского режима.
        /// </summary>
        private void OpenUser()
        {
            Message = string.Empty;

            try
            {
                _openUser();
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }

        /// <summary>
        /// Проверяет пароль и открывает режим сотрудника.
        /// </summary>
        private void OpenEmployee()
        {
            if (Password != EmployeePassword)
            {
                Message = "Неверный пароль сотрудника.";

                Password = string.Empty;

                return;
            }

            Password = string.Empty;
            Message = string.Empty;

            try
            {
                _openEmployee();
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }
    }
}
