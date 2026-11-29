using App_Composition;
using App_Model;
using Ninject;

namespace App_Presenter
{
    /// <summary>
    /// Единая точка входа приложения PRIME TIME.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Инициализирует приложение и запускает выбор интерфейса.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            ApplicationConfiguration.Initialize();

            ApplicationServices.InitializeDatabase();

            using var kernel = ApplicationServices.CreateKernel();

            kernel.Get<InitialDataSeeder>().SeedIfEmpty();

            var presenter = new ApplicationPresenter(kernel);

            presenter.Run();
        }
    }
}