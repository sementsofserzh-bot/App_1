
using System.ComponentModel;

namespace Shared
{
    /// <summary>
    /// Содержит идентификаторы тренера и спортсмена для управления их связью.
    /// </summary>
    public class TrainerAthleteDto : INotifyPropertyChanged
    {
        private int _trainerId;
        private int _athleteId;

        public event PropertyChangedEventHandler PropertyChanged = delegate { };

        public int TrainerId
        {
            get => _trainerId;
            set
            {
                if (_trainerId == value) return;
                _trainerId = value;
                OnPropertyChanged(nameof(TrainerId));
            }
        }

        public int AthleteId
        {
            get => _athleteId;
            set
            {
                if (_athleteId == value) return;
                _athleteId = value;
                OnPropertyChanged(nameof(AthleteId));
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
