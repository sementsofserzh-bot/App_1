using Shared;

namespace App_WinForms
{
    /// <summary>
    /// Графическое представление меню выбора роли.
    /// </summary>
    public partial class MainForm : Form, IMainView
    {
        public event EventHandler? UserRequested;
        public event EventHandler? EmployeeRequested;

        /// <summary>
        /// Инициализирует главную форму.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки сотрудника
        /// и инициирует событие выбора роли сотрудника.
        /// </summary>
        private void buttonEmployee_Click(object sender, EventArgs e)
        {
            EmployeeRequested?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки пользователя
        /// и инициирует событие выбора роли пользователя.
        /// </summary>
        private void buttonUser_Click(object sender, EventArgs e)
        {
            UserRequested?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки выхода и закрывает главную форму.
        /// </summary>
        private void buttonExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Отображает диалоговое окно ввода пароля сотрудника.
        /// Возвращает введённый пароль или null при отмене ввода.
        /// </summary>
        public string? RequestPassword()
        {
            using Form prompt = new Form
            {
                Width = 300,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Авторизация",
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label textLabel = new Label
            {
                Left = 20,
                Top = 20,
                Text = "Введите пароль доступа:",
                AutoSize = true
            };

            TextBox textBox = new TextBox
            {
                Left = 20,
                Top = 45,
                Width = 240,
                UseSystemPasswordChar = true
            };

            Button confirmation = new Button
            {
                Text = "ОК",
                Left = 160,
                Top = 75,
                Width = 100,
                DialogResult = DialogResult.OK
            };

            prompt.AcceptButton = confirmation;

            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);

            return prompt.ShowDialog(this) == DialogResult.OK
                ? textBox.Text
                : null;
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
    }
}