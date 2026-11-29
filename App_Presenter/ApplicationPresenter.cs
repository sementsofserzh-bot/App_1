using App_Console;
using App_WinForms;
using App_Model;
using Ninject;
using System.Windows.Forms;

namespace App_Presenter
{
    /// <summary>
    /// Управляет запуском интерфейсов приложения
    /// и созданием представлений и Presenter.
    /// </summary>
    public class ApplicationPresenter
    {
        private readonly IKernel _kernel;

        /// <summary>
        /// Получает контейнер зависимостей приложения.
        /// </summary>
        public ApplicationPresenter(IKernel kernel)
        {
            _kernel = kernel;
        }

        /// <summary>
        /// Запускает меню выбора интерфейса.
        /// </summary>
        /// <summary>
        /// Запускает меню выбора интерфейса.
        /// </summary>
        public void Run()
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("=== PRIME TIME ===");
                Console.WriteLine("1. Запуск консольного приложения");
                Console.WriteLine("2. Запуск WinForms");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите режим: ");

                char command = Console.ReadKey(true).KeyChar;
                Console.WriteLine(command);

                switch (command)
                {
                    case '1':
                        RunConsole();
                        break;

                    case '2':
                        RunWinForms();
                        break;

                    case '0':
                        return;

                    default:
                        Console.WriteLine("Неизвестная команда.");
                        Console.ReadKey(true);
                        break;
                }
            }
        }
        /// <summary>
        /// Реализвует запуск консольного представления приложения
        /// </summary>
        private void RunConsole()
        {
            var view = new ConsoleMainView();

            var presenter = new MainPresenter(
                view,
                OpenConsoleUser,
                OpenConsoleEmployee,
                3);

            view.Run();
        }
        /// <summary>
        /// Реализвует запуск WinForms представления приложения
        /// </summary>
        private void RunWinForms()
        {
            using var view = new MainForm();

            var presenter = new MainPresenter(
                view,
                () => OpenWinFormsUser(view),
                () => OpenWinFormsEmployee(view),
                1);

            Application.Run(view);
        }
        /// <summary>
        /// Открывает консоль с действиями пользователя
        /// </summary>
        private void OpenConsoleUser()
        {
            var view = new ConsoleUserView();

            var presenter = new UserPresenter(
                view,
                _kernel.Get<IUserLogic>());

            

            view.Run();
        }
        /// <summary>
        /// Открывает консоль с действиями сотрудника
        /// </summary>
        private void OpenConsoleEmployee()
        {
            var view = new ConsoleEmployeeView();

            var presenter = new EmployeePresenter(
                view,
                _kernel.Get<IEmployeeLogic>());

            

            view.Run();
        }
        /// <summary>
        /// Открывает WinForms с действиями пользователя
        /// </summary>
        
        private void OpenWinFormsUser(Form owner)
        {
            using var view = new UserForm();

            var presenter = new UserPresenter(
                view,
                _kernel.Get<IUserLogic>());

            presenter.Initialize();

            view.ShowDialog(owner);
        }

        /// <summary>
        /// Открывает WinForms с действиями сотрудника
        /// </summary>
        private void OpenWinFormsEmployee(Form owner)
        {
            using var view = new EmployeeForm();

            var presenter = new EmployeePresenter(
                view,
                _kernel.Get<IEmployeeLogic>());

            presenter.Initialize();

            view.ShowDialog(owner);
        }
    }
}