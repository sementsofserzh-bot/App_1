
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace App_ViewModel.Infrastructure
{
    /// <summary>
    /// Базовый класс моделей представления.
    /// Обеспечивает уведомления, инициализацию
    /// и отправку запроса на закрытие представления.
    /// </summary>
    public abstract class ViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public event Action? CloseRequested;

        /// <summary>
        /// Изменяет значение поля и уведомляет подписчиков.
        /// </summary>
        protected bool SetProperty<T>(
            ref T field,
            T value,
            [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;

            OnPropertyChanged(propertyName);

            return true;
        }

        /// <summary>
        /// Уведомляет подписчиков об изменении свойства.
        /// </summary>
        protected void OnPropertyChanged(
            [CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Отправляет запрос на закрытие представления.
        /// </summary>
        protected void RequestClose()
        {
            CloseRequested?.Invoke();
        }

        /// <summary>
        /// Инициализирует модель представления
        /// и сообщает о готовности через callback.
        /// </summary>
        public abstract void Initialize(Action onReady);
    }
}
