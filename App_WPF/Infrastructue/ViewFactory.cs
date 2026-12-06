
using System;
using App_ViewModel.Infrastructure;

namespace App_WPF.Infrastructure
{
    /// <summary>
    /// Типизированная фабрика представлений,
    /// сопоставляющая конкретную ViewModel с её View.
    /// </summary>
    public class ViewFactory<TViewModel> : IViewFactory
        where TViewModel : ViewModel
    {
        private readonly Func<TViewModel, View> _factory;

        /// <summary>
        /// Получает делегат создания представления.
        /// </summary>
        public ViewFactory(Func<TViewModel, View> factory)
        {
            _factory = factory
                ?? throw new ArgumentNullException(nameof(factory));
        }

        /// <summary>
        /// Проверяет совместимость модели представления.
        /// </summary>
        public bool CanCreate(ViewModel viewModel)
        {
            return viewModel is TViewModel;
        }

        /// <summary>
        /// Создаёт представление для переданной ViewModel.
        /// </summary>
        public View Create(ViewModel viewModel)
        {
            if (viewModel is not TViewModel typedViewModel)
            {
                throw new ArgumentException(
                    "Несовместимый тип ViewModel.",
                    nameof(viewModel));
            }

            return _factory(typedViewModel);
        }
    }
}
