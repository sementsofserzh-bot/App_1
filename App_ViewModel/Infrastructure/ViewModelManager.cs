
using System;

namespace App_ViewModel.Infrastructure
{
    /// <summary>
    /// Создаёт модели представления, инициализирует их
    /// и уведомляет подписчиков об их готовности.
    /// </summary>
    public class ViewModelManager : IViewModelManager
    {
        public event Action<ViewModel>? ViewModelReady;

        /// <summary>
        /// Создаёт ViewModel и передаёт её подписчикам
        /// после получения callback готовности.
        /// </summary>
        public void CreateViewModel<TViewModel>(
            Func<TViewModel> factory)
            where TViewModel : ViewModel
        {
            ArgumentNullException.ThrowIfNull(factory);

            TViewModel viewModel = factory()
                ?? throw new InvalidOperationException(
                    "Не удалось создать ViewModel.");

            bool isReady = false;

            viewModel.Initialize(() =>
            {
                if (isReady)
                {
                    throw new InvalidOperationException(
                        "ViewModel уже была инициализирована.");
                }

                isReady = true;

                ViewModelReady?.Invoke(viewModel);
            });

            if (!isReady)
            {
                throw new InvalidOperationException(
                    "ViewModel не сообщила о готовности.");
            }
        }
    }
}
