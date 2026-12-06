
using System.ComponentModel;

namespace Shared
{
    /// <summary>
    /// Содержит данные для изменения информации о спортсмене.
    /// </summary>
    public class AthleteEditDto : INotifyPropertyChanged
    {
        private int _id;
        private string? _fullName;
        private int? _gender;
        private int? _trainingType;
        private int? _age;
        private int? _height;
        private int? _weight;
        private int? _trainerId;

        public event PropertyChangedEventHandler? PropertyChanged;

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

        public string? FullName
        {
            get => _fullName;
            set
            {
                if (_fullName == value) return;
                _fullName = value;
                OnPropertyChanged(nameof(FullName));
            }
        }

        public int? Gender
        {
            get => _gender;
            set
            {
                if (_gender == value) return;
                _gender = value;
                OnPropertyChanged(nameof(Gender));
            }
        }

        public int? TrainingType
        {
            get => _trainingType;
            set
            {
                if (_trainingType == value) return;
                _trainingType = value;
                OnPropertyChanged(nameof(TrainingType));
            }
        }

        public int? Age
        {
            get => _age;
            set
            {
                if (_age == value) return;
                _age = value;
                OnPropertyChanged(nameof(Age));
            }
        }

        public int? Height
        {
            get => _height;
            set
            {
                if (_height == value) return;
                _height = value;
                OnPropertyChanged(nameof(Height));
            }
        }

        public int? Weight
        {
            get => _weight;
            set
            {
                if (_weight == value) return;
                _weight = value;
                OnPropertyChanged(nameof(Weight));
            }
        }

        public int? TrainerId
        {
            get => _trainerId;
            set
            {
                if (_trainerId == value) return;
                _trainerId = value;
                OnPropertyChanged(nameof(TrainerId));
            }
        }

        /// <summary>
        /// Уведомляет подписчиков об изменении свойства.
        /// </summary>
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
