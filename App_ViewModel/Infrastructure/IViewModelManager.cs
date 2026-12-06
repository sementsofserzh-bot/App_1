namespace App_ViewModel.Infrastructure
{
    /// <summary>
    /// Определяет контракт создания и инициализации
    /// моделей представления.
    /// </summary>
    public interface IViewModelManager
    {
        event Action<ViewModel>? ViewModelReady;

        /// <summary>
        /// Создаёт и инициализирует модель представления
        /// с использованием типизированной фабрики.
        /// </summary>
        void CreateViewModel<TViewModel>(
            Func<TViewModel> factory)
            where TViewModel : ViewModel;
    }
}
