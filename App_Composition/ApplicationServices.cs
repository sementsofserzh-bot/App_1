using DataAccessLayer;
using Ninject;

namespace App_Composition
{
    /// <summary>
    /// Обеспечивает инициализацию базы данных
    /// и создание контейнера зависимостей.
    /// </summary>
    public static class ApplicationServices
    {
        /// <summary>
        /// Создаёт таблицы локальной базы данных при необходимости.
        /// </summary>
        public static void InitializeDatabase()
            => DatabaseInitializer.Initialize();

        /// <summary>
        /// Создаёт контейнер Ninject с привязками приложения.
        /// </summary>
        public static IKernel CreateKernel()
            => new StandardKernel(new ApplicationModule());
    }
}