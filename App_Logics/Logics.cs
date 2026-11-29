using Essence;
using Shared;

namespace App_Model
{
    /// <summary>Сохраняет общий API приложения и направляет вызовы профильным сервисам.</summary>
    public class Logics : IUserLogic, IEmployeeLogic
    {
        private readonly ITrainerService _trainers;
        private readonly IAthleteService _athletes;
        private readonly IRegistrationLogic _registration;
        private readonly ITrainingPlanLogic _trainingPlans;
        private readonly ITrainerMatchingLogic _matching;
        private readonly ITrainerRatingLogic _rating;

        /// <summary>Собирает общий фасад из профильных сервисов бизнес-логики.</summary>
        public Logics(ITrainerService trainers, IAthleteService athletes,
            IRegistrationLogic registration, ITrainingPlanLogic trainingPlans,
            ITrainerMatchingLogic matching, ITrainerRatingLogic rating)
        {
            _trainers = trainers ?? throw new ArgumentNullException(nameof(trainers));
            _athletes = athletes ?? throw new ArgumentNullException(nameof(athletes));
            _registration = registration ?? throw new ArgumentNullException(nameof(registration));
            _trainingPlans = trainingPlans ?? throw new ArgumentNullException(nameof(trainingPlans));
            _matching = matching ?? throw new ArgumentNullException(nameof(matching));
            _rating = rating ?? throw new ArgumentNullException(nameof(rating));
        }

        public List<Trainer> BD_Trainer => _trainers.BD_Trainer;
        public List<Athlete> BD_Athlete => _athletes.BD_Athlete;

        /// <summary>
        /// Передаёт данные нового тренера профильному сервису
        /// и возвращает созданного тренера.
        /// </summary>
        public Trainer AddTrainer(string fullname, Gendre gendre, TrainingType trainingType,
            int age, int workExperience) =>
            _trainers.AddTrainer(fullname, gendre, trainingType, age, workExperience);

        /// <summary>
        /// Передаёт данные нового спортсмена профильному сервису
        /// и возвращает созданного спортсмена.
        /// </summary>
        public Athlete AddAthlete(string fullname, Gendre gendre, TrainingType trainingType,
            int age, int height, int weight) =>
            _athletes.AddAthlete(fullname, gendre, trainingType, age, height, weight);

        /// <summary>
        /// Делегирует удаление тренера по его идентификатору.
        /// </summary>
        public bool? RemoveTrainer(int id) => _trainers.RemoveTrainer(id);

        /// <summary>
        /// Делегирует удаление спортсмена по его идентификатору.
        /// </summary>
        public bool? RemoveAthlete(int id) => _athletes.RemoveAthlete(id);

        /// <summary>
        /// Выполняет поиск тренера по его идентификатору через профильный сервис.
        /// </summary>
        public Trainer? CheckTrainer(int id) => _trainers.CheckTrainer(id);

        /// <summary>
        /// Выполняет поиск спортсмена по его идентификатору через профильный сервис.
        /// </summary>
        public Athlete? CheckAthlete(int id) => _athletes.CheckAthlete(id);

        /// <summary>
        /// Делегирует обновление данных тренера,
        /// включая прикрепление и открепление спортсменов.
        /// </summary>
        public Trainer? UpdateInfoTrainer(int id, string? fullname, Gendre? gendre,
            TrainingType? trainingType, int? age, int? workExperience,
            List<Athlete>? deleteathlete, List<Athlete>? addathlete) =>
            _trainers.UpdateInfoTrainer(id, fullname, gendre, trainingType, age,
                workExperience, deleteathlete, addathlete);

        /// <summary>
        /// Делегирует обновление данных спортсмена,
        /// включая изменение характеристик и назначенного тренера.
        /// </summary>
        public Athlete? UpdateInfoAthlete(int id, string? fullname, Gendre? gendre,
            int? age, int? height, int? weight, TrainingType? trainingType, Trainer? trainer) =>
            _athletes.UpdateInfoAthlete(id, fullname, gendre, age, height, weight,
                trainingType, trainer);

        /// <summary>
        /// Делегирует регистрацию спортсмена за тренером
        /// и возвращает результат операции.
        /// </summary>
        public bool Registration(Trainer trainer, Athlete athlete) =>
            _registration.Registration(trainer, athlete);

        /// <summary>
        /// Запрашивает у профильного сервиса план персональной тренировки спортсмена.
        /// </summary>
        public string PersonalTraining(Athlete athlete) =>
            _trainingPlans.PersonalTraining(athlete);

        /// <summary>
        /// Запрашивает список подходящих тренеров для выбранного спортсмена.
        /// </summary>
        public List<Trainer> PersonalFilterTrainers(Athlete athlete) =>
            _matching.PersonalFilterTrainers(athlete);

        /// <summary>
        /// Получает список тренеров, сформированный сервисом рейтинга.
        /// </summary>
        public List<Trainer> RateTrainers() => _rating.RateTrainers();

        /// <summary>
        /// Делегирует расчёт рейтинга выбранного тренера.
        /// </summary>
        public double CalculateRating(Trainer trainer) => _rating.CalculateRating(trainer);

        /// <summary>
        /// Делегирует расчёт процента совместимости тренера и спортсмена.
        /// </summary>
        public int CalculateMatchPercentage(Trainer trainer, Athlete athlete) =>
            _matching.CalculateMatchPercentage(trainer, athlete);
    }
}