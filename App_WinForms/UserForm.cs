using Shared;

namespace App_WinForms
{
    /// <summary>
    /// Реализует графическое представление пользователя
    /// на основе Windows Forms и интерфейса IUserView.
    /// </summary>
    public partial class UserForm : Form, IUserView
    {
        public event EventHandler? RefreshAthletesRequested;
        public event EventHandler? RefreshTrainersRequested;
        public event EventHandler? AddAthleteRequested;
        public event EventHandler? RefreshRatingRequested;
        public event EventHandler? RegisterAthleteRequested;
        public event EventHandler? PersonalTrainingRequested;
        public event EventHandler? FilterTrainersRequested;
        public event EventHandler? SignUpFromFilterRequested;

        public AthleteInputDto NewAthlete { get; private set; } = new();

        public int SelectedRegistrationAthleteId =>
            (comboRegistrationAthlete.SelectedItem as AthleteDto)?.Id ?? 0;

        public int SelectedRegistrationTrainerId =>
            (comboRegistrationTrainer.SelectedItem as TrainerDto)?.Id ?? 0;

        public int SelectedPersonalAthleteId =>
            (comboPersonalAthlete.SelectedItem as AthleteDto)?.Id ?? 0;

        public int SelectedFilterAthleteId =>
            (comboFilterAthlete.SelectedItem as AthleteDto)?.Id ?? 0;

        public int SelectedFilteredTrainerId
        {
            get
            {
                if (dataGridFilter.SelectedRows.Count == 0)
                    return 0;

                object? value =
                    dataGridFilter.SelectedRows[0].Cells[0].Value;

                return value != null
                    ? Convert.ToInt32(value)
                    : 0;
            }
        }

        /// <summary>
        /// Инициализирует пользовательскую форму и настраивает элементы управления.
        /// </summary>
        public UserForm()
        {
            InitializeComponent();
            FillEnums();

            comboGender.SelectedIndexChanged +=
                comboGender_SelectedIndexChanged;

            dataGridFilter.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridFilter.MultiSelect = false;
        }

        /// <summary>
        /// Заполняет выпадающие списки значениями перечислений
        /// пола и типов тренировок, устанавливая начальные значения.
        /// </summary>
        private void FillEnums()
        {
            comboGender.Items.Clear();
            comboTrainingType.Items.Clear();

            comboGender.Items.AddRange(
                Enum.GetValues<Gendre>()
                    .Cast<object>()
                    .ToArray());

            if (comboGender.Items.Count > 0)
                comboGender.SelectedIndex = 0;

            UpdateTrainingTypesForSelectedGender();
        }

        /// <summary>
        /// Возвращает доступные типы тренировок
        /// для указанного пола спортсмена.
        /// </summary>
        private static TrainingType[] GetTrainingTypes(
            Gendre gender)
        {
            return Enum.GetValues<TrainingType>()
                .Where(t => t.ToString().StartsWith(
                    $"{gender}_",
                    StringComparison.Ordinal))
                .ToArray();
        }

        /// <summary>
        /// Обновляет выпадающий список типов тренировок
        /// в соответствии с выбранным полом спортсмена.
        /// </summary>
        private void UpdateTrainingTypesForSelectedGender()
        {
            if (comboGender.SelectedItem is not Gendre gender)
                return;

            TrainingType[] types = GetTrainingTypes(gender);

            comboTrainingType.Items.Clear();

            comboTrainingType.Items.AddRange(
                types.Cast<object>().ToArray());

            if (types.Length > 0)
                comboTrainingType.SelectedIndex = 0;
        }

        /// <summary>
        /// Обрабатывает изменение выбранного пола спортсмена
        /// и обновляет список доступных типов тренировок.
        /// </summary>
        private void comboGender_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            UpdateTrainingTypesForSelectedGender();
        }

        /// <summary>
        /// Привязывает коллекцию объектов к выпадающему списку
        /// и восстанавливает предыдущий выбор по идентификатору.
        /// </summary>
        private static void BindCombo<T>(
            ComboBox combo,
            IReadOnlyList<T> items,
            Func<T, int> getId) where T : class
        {
            int selectedId = 0;

            if (combo.SelectedItem is T current)
                selectedId = getId(current);

            combo.DataSource = null;
            combo.DisplayMember = "FullName";
            combo.DataSource = items.ToList();

            if (selectedId > 0)
            {
                T? selected = items.FirstOrDefault(
                    x => getId(x) == selectedId);

                if (selected != null)
                    combo.SelectedItem = selected;
            }
        }

        /// <summary>
        /// Обновляет списки спортсменов для регистрации,
        /// подбора персональной тренировки и выбора тренера.
        /// </summary>
        public void ShowAthletes(IReadOnlyList<AthleteDto> athletes)
        {
            BindCombo(
                comboRegistrationAthlete,
                athletes,
                a => a.Id);

            BindCombo(
                comboPersonalAthlete,
                athletes,
                a => a.Id);

            BindCombo(
                comboFilterAthlete,
                athletes,
                a => a.Id);
        }

        /// <summary>
        /// Обновляет выпадающий список тренеров,
        /// доступных для регистрации спортсмена.
        /// </summary>
        public void ShowTrainers(IReadOnlyList<TrainerDto> trainers)
        {
            BindCombo(
                comboRegistrationTrainer,
                trainers,
                t => t.Id);
        }

        /// <summary>
        /// Отображает рейтинг тренеров в таблице с указанием их позиции,
        /// характеристик и количества закреплённых спортсменов.
        /// </summary>
        public void ShowRating(
            IReadOnlyList<TrainerRatingDto> rating)
        {
            dataGridRating.Rows.Clear();

            foreach (TrainerRatingDto item in rating)
            {
                TrainerDto trainer = item.Trainer;

                dataGridRating.Rows.Add(
                    item.Position,
                    trainer.Id,
                    trainer.FullName,
                    (Gendre)trainer.Gender,
                    trainer.Age,
                    trainer.WorkExperience,
                    item.AthleteCount,
                    (TrainingType)trainer.TrainingType);
            }
        }

        /// <summary>
        /// Отображает полученный план персональной тренировки
        /// спортсмена в соответствующем текстовом поле.
        /// </summary>
        public void ShowPersonalTraining(string trainingPlan)
        {
            textPersonalResult.Text = trainingPlan;
        }

        /// <summary>
        /// Отображает результаты подбора тренеров в таблице
        /// с указанием их характеристик и процента совместимости.
        /// </summary>
        public void ShowFilteredTrainers(
            IReadOnlyList<TrainerMatchDto> trainers)
        {
            dataGridFilter.Rows.Clear();

            foreach (TrainerMatchDto item in trainers)
            {
                TrainerDto trainer = item.Trainer;

                dataGridFilter.Rows.Add(
                    trainer.Id,
                    trainer.FullName,
                    (Gendre)trainer.Gender,
                    (TrainingType)trainer.TrainingType,
                    trainer.Age,
                    trainer.WorkExperience,
                    item.AthleteCount,
                    $"{item.MatchPercentage}%");
            }

            dataGridFilter.ClearSelection();
        }

        /// <summary>
        /// Отображает информационное сообщение в диалоговом окне.
        /// </summary>
        public void ShowMessage(string message)
        {
            MessageBox.Show(
                message,
                "Информация",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /// <summary>
        /// Отображает сообщение об ошибке в диалоговом окне.
        /// </summary>
        public void ShowError(string message)
        {
            MessageBox.Show(
                message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки добавления спортсмена,
        /// проверяет введённые данные, формирует DTO
        /// и инициирует событие добавления спортсмена.
        /// </summary>
        private void buttonAddAthlete_Click(
            object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textFullName.Text))
            {
                ShowError("Введите ФИО атлета.");
                return;
            }

            if (!int.TryParse(textAge.Text, out int age) ||
                !int.TryParse(textHeight.Text, out int height) ||
                !int.TryParse(textWeight.Text, out int weight))
            {
                ShowError(
                    "Возраст, рост и вес должны быть целыми числами.");
                return;
            }

            if (comboGender.SelectedItem is not Gendre gender ||
                comboTrainingType.SelectedItem is not TrainingType type)
            {
                ShowError("Выберите пол и тип тренировки.");
                return;
            }

            NewAthlete = new AthleteInputDto
            {
                FullName = textFullName.Text.Trim(),
                Gender = (int)gender,
                TrainingType = (int)type,
                Age = age,
                Height = height,
                Weight = weight
            };

            AddAthleteRequested?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки регистрации,
        /// проверяет выбор спортсмена и тренера
        /// и инициирует событие регистрации спортсмена за тренером.
        /// </summary>
        private void buttonRegistration_Click(
            object sender, EventArgs e)
        {
            if (SelectedRegistrationAthleteId <= 0 ||
                SelectedRegistrationTrainerId <= 0)
            {
                ShowError("Выберите атлета и тренера.");
                return;
            }

            RegisterAthleteRequested?.Invoke(
                this, EventArgs.Empty);
        }

        /// <summary>
        /// Проверяет наличие выбранного спортсмена
        /// и инициирует событие подбора персональной тренировки.
        /// </summary>
        private void buttonPersonalTraining_Click(
            object sender, EventArgs e)
        {
            if (SelectedPersonalAthleteId <= 0)
            {
                ShowError("Сначала выберите или добавьте атлета.");
                return;
            }

            PersonalTrainingRequested?.Invoke(
                this, EventArgs.Empty);
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки подбора тренеров,
        /// проверяет выбор спортсмена и инициирует соответствующее событие.
        /// </summary>
        private void buttonFilter_Click(
            object sender, EventArgs e)
        {
            if (SelectedFilterAthleteId <= 0)
            {
                ShowError("Выберите атлета.");
                return;
            }

            FilterTrainersRequested?.Invoke(
                this, EventArgs.Empty);
        }

        /// <summary>
        /// Проверяет выбор спортсмена и тренера из результатов подбора
        /// и инициирует событие записи спортсмена к выбранному тренеру.
        /// </summary>
        private void buttonSignUpFromFilter_Click(
            object sender, EventArgs e)
        {
            if (SelectedFilterAthleteId <= 0)
            {
                ShowError("Выберите атлета вверху страницы.");
                return;
            }

            if (SelectedFilteredTrainerId <= 0)
            {
                ShowError(
                    "Выберите тренера из таблицы подбора.");
                return;
            }

            SignUpFromFilterRequested?.Invoke(
                this, EventArgs.Empty);
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки обновления рейтинга
        /// и инициирует событие получения актуального рейтинга тренеров.
        /// </summary>
        private void buttonRefreshRating_Click(
            object sender, EventArgs e)
        {
            RefreshRatingRequested?.Invoke(
                this, EventArgs.Empty);
        }
    }
}