using Shared;

namespace App_Console
{
    /// <summary>
    /// Реализует консольное меню выбора роли.
    /// </summary>
    public class ConsoleMainView : IMainView
    {
        public event EventHandler? UserRequested;
        public event EventHandler? EmployeeRequested;

        /// <summary>
        /// Запускает консольное меню выбора роли.
        /// </summary>
        public void Run()
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("=== PRIME TIME ===");
                Console.WriteLine("1. Сотрудник");
                Console.WriteLine("2. Пользователь");
                Console.WriteLine("0. Назад");
                Console.Write("Выберите роль: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        EmployeeRequested?.Invoke(this, EventArgs.Empty);
                        break;

                    case "2":
                        UserRequested?.Invoke(this, EventArgs.Empty);
                        break;

                    case "0":
                    case null:
                        return;

                    default:
                        ShowError("Неизвестная команда.");
                        break;
                }
            }
        }
        /// <summary>
        /// Метод для запрашивания ввода пароля
        /// </summary>
        /// <returns></returns>
        public string? RequestPassword()
        {
            Console.Write("Введите пароль: ");
            return Console.ReadLine();
        }
        /// <summary>
        /// Метод для отображения сообщения
        /// </summary>
        /// <param name="message"></param>
        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
            Console.ReadKey(true);
        }
        /// <summary>
        /// Метод для отображения ошибки
        /// </summary>
        /// <param name="message"></param>
        public void ShowError(string message)
        {
            Console.WriteLine(message);
            Console.ReadKey(true);
        }
    }
}