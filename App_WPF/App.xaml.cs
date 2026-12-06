
using System;
using System.Windows;
using App_Composition;
using App_Model;
using App_ViewModel.Infrastructure;
using App_ViewModel.Main;
using App_ViewModel.User;
using App_ViewModel.Employee;
using App_WPF.Infrastructure;
using App_WPF.User;
using App_WPF.Employee;
using Ninject;

namespace App_WPF
{
    /// <summary>
    /// Выполняет запуск WPF-приложения
    /// и связывает его архитектурные компоненты.
    /// </summary>
    public partial class App : Application
    {
        private IKernel? _kernel;

        private ViewManager? _viewManager;

        /// <summary>
        /// Инициализирует базу данных, контейнер зависимостей
        /// и запускает приложение через ViewModelFirst.
        /// </summary>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                ApplicationServices.InitializeDatabase();

                IKernel kernel =
                    ApplicationServices.CreateKernel();

                _kernel = kernel;

                kernel.Get<InitialDataSeeder>().SeedIfEmpty();

                ViewManager manager = new ViewManager(
                    () => new ViewModelManager());

                _viewManager = manager;

                manager.Register<MainViewModel>(
                    _ => new MainWindow());

                manager.Register<UserViewModel>(
                    _ => new UserView());

                manager.Register<EmployeeViewModel>(
                    _ => new EmployeeView());

                manager.Register<TrainerEditViewModel>(
                    _ => new TrainerEditView());

                manager.Register<AthleteEditViewModel>(
                    _ => new AthleteEditView());

                manager.Start(() => new MainViewModel(

                    () => manager.ViewModels.CreateViewModel(
                        () => new UserViewModel(
                            kernel.Get<IUserLogic>())),

                    () => manager.ViewModels.CreateViewModel(
                        () => new EmployeeViewModel(
                            kernel.Get<IEmployeeLogic>(),
                            manager.ViewModels))
                ));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка запуска PRIME TIME",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Shutdown(-1);
            }
        }

        /// <summary>
        /// Освобождает ресурсы менеджера и DI-контейнера
        /// при завершении приложения.
        /// </summary>
        protected override void OnExit(ExitEventArgs e)
        {
            _viewManager?.Dispose();

            _kernel?.Dispose();

            base.OnExit(e);
        }
    }
}
