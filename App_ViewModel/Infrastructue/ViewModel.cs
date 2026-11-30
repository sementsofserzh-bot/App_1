namespace App_ViewModel.Infrastructure
{
    /// <summary>
    /// Базовый класс всех моделей представления приложения.
    /// </summary>
    public abstract class ViewModel
    {
        /// <summary>
        /// Выполняет инициализацию модели представления
        /// и сообщает о готовности через callback.
        /// </summary>
        public abstract void Initialize(Action onReady);
    }
}