
using System.ComponentModel;

namespace Shared
{
    /// <summary>
    /// Содержит данные тренера для отображения в рейтинге.
    /// </summary>
    public class TrainerRatingDto : INotifyPropertyChanged
    {
        private int _position;
        private TrainerDto _trainer = new();
        private int _athleteCount;

        public event PropertyChangedEventHandler PropertyChanged = delegate { };

        public int Position
        {
            get => _position;
            set
            {
                if (_position == value) return;
                _position = value;
                OnPropertyChanged(nameof(Position));
            }
        }

        public TrainerDto Trainer
        {
            get => _trainer;
            set
            {
                if (_trainer == value) return;
                _trainer = value;
                OnPropertyChanged(nameof(Trainer));
            }
        }

        public int AthleteCount
        {
            get => _athleteCount;
            set
            {
                if (_athleteCount == value) return;
                _athleteCount = value;
                OnPropertyChanged(nameof(AthleteCount));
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
