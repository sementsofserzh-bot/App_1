
using System.ComponentModel;

namespace Shared
{
    /// <summary>
    /// Содержит информацию о соответствии тренера критериям подбора.
    /// </summary>
    public class TrainerMatchDto : INotifyPropertyChanged
    {
        private TrainerDto _trainer = new();
        private int _matchPercentage;
        private int _athleteCount;

        public event PropertyChangedEventHandler PropertyChanged = delegate { };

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

        public int MatchPercentage
        {
            get => _matchPercentage;
            set
            {
                if (_matchPercentage == value) return;
                _matchPercentage = value;
                OnPropertyChanged(nameof(MatchPercentage));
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
