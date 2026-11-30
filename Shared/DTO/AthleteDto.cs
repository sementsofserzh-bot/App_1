
using System.ComponentModel;

namespace Shared
{
    /// <summary>
    /// Содержит данные спортсмена для передачи между слоями приложения.
    /// </summary>
    public class AthleteDto : INotifyPropertyChanged
    {
        private int _id;
        private string _fullName = string.Empty;
        private int _gender;
        private int _age;
        private int _height;
        private int _weight;
        private int _trainingType;
        private int? _trainerId;
        private string _trainerName = string.Empty;
        private int? _personalTrainingType;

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

        public string TrainerName
        {
            get => _trainerName;
            set
            {
                if (_trainerName == value) return;
                _trainerName = value;
                OnPropertyChanged(nameof(TrainerName));
            }
        }

        public int? PersonalTrainingType
        {
            get => _personalTrainingType;
            set
            {
                if (_personalTrainingType == value) return;
                _personalTrainingType = value;
                OnPropertyChanged(nameof(PersonalTrainingType));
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
