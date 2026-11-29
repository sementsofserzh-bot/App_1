namespace Shared
{
    /// <summary>
    /// Определяет контракт представления выбора роли.
    /// </summary>
    public interface IMainView : IView
    {
        event EventHandler? UserRequested;
        event EventHandler? EmployeeRequested;
        /// <summary>
        /// Запрашивает у пользователя пароль или возвращает null если ничего не введено
        /// </summary>
        /// <returns></returns>
        string? RequestPassword();
    }
}