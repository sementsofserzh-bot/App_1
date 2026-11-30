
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
        /// Проверяет, может ли фабрика создать представление
        /// для указанной модели представления.
        /// </summary>
        bool CanCreate(ViewModel viewModel);

        /// <summary>
        /// Создаёт представление для указанной модели представления.
        /// </summary>
        View Create(ViewModel viewModel);
    }
}
