using Shared;

namespace App_Presenter
{
    /// <summary>
    /// Управляет выбором роли и проверкой пароля сотрудника.
    /// </summary>
    public class MainPresenter
    {
        private readonly IMainView _view;
        private readonly Action _openUser;
        private readonly Action _openEmployee;
        private readonly int _maxAttempts;

        private const string Password = "1234";

        /// <summary>
        /// Получает представление и подписывается на его события.
        /// </summary>
        public MainPresenter(
            IMainView view,
            Action openUser,
            Action openEmployee,
            int maxAttempts)
        {
            _view = view;
            _openUser = openUser;
            _openEmployee = openEmployee;
            _maxAttempts = maxAttempts;

            _view.UserRequested += OnUserRequested;
            _view.EmployeeRequested += OnEmployeeRequested;
        }
        /// <summary>
        /// Обрабатывает запрос на выбор роли пользователя.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void OnUserRequested(object? sender, EventArgs e)
        {
            _openUser();
        }
        /// <summary>
        /// Обрабатывает запрос на выбор роли сотрудника.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnEmployeeRequested(object? sender, EventArgs e)
        {
            for (int i = 0; i < _maxAttempts; i++)
            {
                string? password = _view.RequestPassword();

                if (password == null)
                    return;

                if (password == Password)
                {
                    _openEmployee();
                    return;
                }

                _view.ShowError(
                    $"Неверный пароль. Осталось попыток: {_maxAttempts - i - 1}");
            }
        }
    }
}