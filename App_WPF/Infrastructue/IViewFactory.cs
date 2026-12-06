
using App_ViewModel.Infrastructure;

namespace App_WPF.Infrastructure
{
    /// <summary>
    /// Определяет контракт создания представления
    /// для соответствующей модели представления.
    /// </summary>
    public interface IViewFactory
    {
        /// <summary>
        /// Проверяет соответствие ViewModel данной фабрике.
        /// </summary>
        bool CanCreate(ViewModel viewModel);

        /// <summary>
        /// Создаёт представление для ViewModel.
        /// </summary>
        View Create(ViewModel viewModel);
    }
}
