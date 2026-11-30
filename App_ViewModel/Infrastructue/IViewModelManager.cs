
using App_ViewModel.Infrastructue;
using System;

namespace App_ViewModel.Infrastructure
{
    /// <summary>
    /// Определяет контракт управления созданием
    /// и передачей готовых моделей представления.
    /// </summary>
    public interface IViewModelManager
    {
        /// <summary>
        /// Возникает после завершения инициализации ViewModel.
        /// </summary>
        event Action<ViewModel>? ViewModelReady;

        /// <summary>
        /// Создаёт и инициализирует модель представления
        /// с использованием типизированной фабрики.
        /// </summary>
        void CreateViewModel<TViewModel>(Func<TViewModel> factory)
            where TViewModel : ViewModel;
    }
}
