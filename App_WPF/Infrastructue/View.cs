
using System;
using System.Windows;

namespace App_WPF.Infrastructure
{
    /// <summary>
    /// Базовый класс представлений WPF-приложения.
    /// </summary>
    public class View : Window
    {
        public event Action? ViewClosed;

        /// <summary>
        /// Уведомляет подписчиков о закрытии окна.
        /// </summary>
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            ViewClosed?.Invoke();
        }
    }
}
