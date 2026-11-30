
using System.Collections.Generic;
using System.ComponentModel;

namespace Shared
{
    /// <summary>
    /// Содержит данные тренера для передачи между слоями приложения,
    /// включая информацию о закреплённых спортсменах.
    /// </summary>
    public class TrainerDto : INotifyPropertyChanged
    {
        private int _id;
        private string _fullName = string.Empty;
        private int _gender;
        private int _trainingType;
        private int _age;
        private int _workExperience;
        private double _rating;
        private List<AthleteSummaryDto> _athletes = new();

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

        public int WorkExperience
        {
            get => _workExperience;
            set
            {
                if (_workExperience == value) return;
                _workExperience = value;
                OnPropertyChanged(nameof(WorkExperience));
            }
        }

        public double Rating
        {
            get => _rating;
            set
            {
                if (_rating == value) return;
                _rating = value;
                OnPropertyChanged(nameof(Rating));
            }
        }

        public List<AthleteSummaryDto> Athletes
        {
            get => _athletes;
            set
            {
                if (_athletes == value) return;
                _athletes = value;
                OnPropertyChanged(nameof(Athletes));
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
