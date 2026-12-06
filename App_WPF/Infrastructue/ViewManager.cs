
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using App_ViewModel.Infrastructure;

namespace App_WPF.Infrastructure
{
    /// <summary>
    /// Управляет представлениями приложения
    /// в соответствии с подходом ViewModelFirst.
    /// </summary>
    public class ViewManager : IDisposable
    {
        private readonly IViewModelManager _viewModelManager;

        private readonly List<IViewFactory> _factories = new();

        private readonly Dictionary<ViewModel, View> _openedViews = new();

        private readonly Stack<View> _modalViews = new();

        private View? _mainView;

        public IViewModelManager ViewModels => _viewModelManager;

        /// <summary>
        /// Создаёт менеджер ViewModel и подписывается
        /// на событие готовности модели представления.
        /// </summary>
        public ViewManager(
            Func<IViewModelManager> managerFactory)
        {
            ArgumentNullException.ThrowIfNull(managerFactory);

            _viewModelManager = managerFactory()
                ?? throw new InvalidOperationException(
                    "Не удалось создать ViewModelManager.");

            _viewModelManager.ViewModelReady += OnViewModelReady;
        }

        /// <summary>
        /// Регистрирует фабрику представления
        /// для определённого типа ViewModel.
        /// </summary>
        public void Register<TViewModel>(
            Func<TViewModel, View> factory)
            where TViewModel : ViewModel
        {
            _factories.Add(
                new ViewFactory<TViewModel>(factory));
        }

        /// <summary>
        /// Запускает создание главной модели представления.
        /// </summary>
        public void Start<TViewModel>(
            Func<TViewModel> factory)
            where TViewModel : ViewModel
        {
            if (_mainView != null)
            {
                throw new InvalidOperationException(
                    "Главное окно уже открыто.");
            }

            _viewModelManager.CreateViewModel(factory);
        }

        /// <summary>
        /// Получает готовую ViewModel, создаёт представление,
        /// устанавливает контекст данных и открывает окно.
        /// </summary>
        private void OnViewModelReady(ViewModel viewModel)
        {
            if (_openedViews.ContainsKey(viewModel))
            {
                throw new InvalidOperationException(
                    "Окно для данной ViewModel уже открыто.");
            }

            IViewFactory? factory = _factories.SingleOrDefault(
                f => f.CanCreate(viewModel));

            if (factory == null)
            {
                throw new InvalidOperationException(
                    "Для ViewModel не зарегистрировано представление.");
            }

            View view = factory.Create(viewModel);

            view.DataContext = viewModel;

            bool isMainView = _mainView == null;

            if (!isMainView)
            {
                view.Owner = _modalViews.Count > 0
                    ? _modalViews.Peek()
                    : _mainView;
            }

            _openedViews.Add(viewModel, view);

            viewModel.CloseRequested += view.Close;

            void HandleClosed()
            {
                viewModel.CloseRequested -= view.Close;
                view.ViewClosed -= HandleClosed;

                _openedViews.Remove(viewModel);

                if (isMainView)
                    _mainView = null;
            }

            view.ViewClosed += HandleClosed;

            if (isMainView)
            {
                _mainView = view;

                Application.Current.MainWindow = view;

                view.Show();
            }
            else
            {
                _modalViews.Push(view);

                try
                {
                    view.ShowDialog();
                }
                finally
                {
                    _modalViews.Pop();
                }
            }
        }

        /// <summary>
        /// Закрывает представление указанной ViewModel.
        /// </summary>
        public void Close(ViewModel viewModel)
        {
            if (_openedViews.TryGetValue(viewModel, out View? view))
            {
                view.Close();
            }
        }

        /// <summary>
        /// Освобождает подписку на события менеджера ViewModel.
        /// </summary>
        public void Dispose()
        {
            _viewModelManager.ViewModelReady -= OnViewModelReady;
        }
    }
}
