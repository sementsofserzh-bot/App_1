
using System.ComponentModel;

namespace Shared
{
    /// <summary>
    /// Содержит краткую информацию о спортсмене: идентификатор и ФИО.
    /// </summary>
    public class AthleteSummaryDto : INotifyPropertyChanged
    {
        private int _id;
        private string _fullName = string.Empty;

        public event PropertyChangedEventHandler PropertyChanged = delegate { };

        public int Id
        {
            get => _id;
            set
            {
                if (_id == value) return;
                _id = value;
                OnPropertyChanged(nameof(Id));
            }
        }

        public string FullName
        {
            get => _fullName;
            set
            {
                if (_fullName == value) return;
                _fullName = value;
                OnPropertyChanged(nameof(FullName));
            }
        }

        /// <summary>
        /// Уведомляет подписчиков об изменении указанного свойства.
        /// </summary>
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
