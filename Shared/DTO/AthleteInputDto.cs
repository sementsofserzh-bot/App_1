
using System.ComponentModel;

namespace Shared
{
    /// <summary>
    /// Содержит исходные данные спортсмена,
    /// передаваемые между представлением и Presenter
    /// при создании нового спортсмена.
    /// </summary>
    public class AthleteInputDto : INotifyPropertyChanged
    {
        private string _fullName = string.Empty;
        private int _gender;
        private int _trainingType;
        private int _age;
        private int _height;
        private int _weight;

        public event PropertyChangedEventHandler PropertyChanged = delegate { };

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

        public int Gender
        {
            get => _gender;
            set
            {
                if (_gender == value) return;
                _gender = value;
                OnPropertyChanged(nameof(Gender));
            }
        }

        public int TrainingType
        {
            get => _trainingType;
            set
            {
                if (_trainingType == value) return;
                _trainingType = value;
                OnPropertyChanged(nameof(TrainingType));
            }
        }

        public int Age
        {
            get => _age;
            set
            {
                if (_age == value) return;
                _age = value;
                OnPropertyChanged(nameof(Age));
            }
        }

        public int Height
        {
            get => _height;
            set
            {
                if (_height == value) return;
                _height = value;
                OnPropertyChanged(nameof(Height));
            }
        }

        public int Weight
        {
            get => _weight;
            set
            {
                if (_weight == value) return;
                _weight = value;
                OnPropertyChanged(nameof(Weight));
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
