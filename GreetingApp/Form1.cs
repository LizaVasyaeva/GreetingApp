using System;
using System.Drawing;
using System.Windows.Forms;

namespace GreetingApp
{
    public partial class Form1 : Form
    {
        // Элементы управления
        private Label titleLabel;
        private Label nameLabel;
        private TextBox nameTextBox;
        private Button greetButton;
        private Label greetingLabel;
        private Label instructionLabel;
        private Panel historyPanel;
        private ListBox historyListBox;

        public Form1()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            // Настройка формы
            this.Text = "Приветствие";
            this.Size = new Size(450, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(255, 255, 220); // Светло-желтый фон

            // Заголовок (укоротил, чтобы помещался)
            titleLabel = new Label
            {
                Text = "ПРИВЕТСТВИЕ ПО ИМЕНИ",
                Location = new Point(80, 20),
                Size = new Size(280, 35),
                Font = new Font("Arial", 14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.DarkBlue,
                BackColor = Color.LightGreen,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Инструкция
            instructionLabel = new Label
            {
                Text = "Введите имя и нажмите кнопку:",
                Location = new Point(50, 70),
                Size = new Size(350, 20),
                Font = new Font("Arial", 10, FontStyle.Italic),
                ForeColor = Color.DarkGreen
            };

            // Метка для поля ввода
            nameLabel = new Label
            {
                Text = "Имя:",
                Location = new Point(50, 110),
                Size = new Size(40, 25),
                Font = new Font("Arial", 11, FontStyle.Bold)
            };

            // Поле ввода имени
            nameTextBox = new TextBox
            {
                Location = new Point(100, 110),
                Size = new Size(180, 25),
                Font = new Font("Arial", 11),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Кнопка приветствия (укоротил надпись)
            greetButton = new Button
            {
                Text = "Поприветствовать",
                Location = new Point(290, 108),
                Size = new Size(120, 30),
                Font = new Font("Arial", 9, FontStyle.Bold),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat
            };
            greetButton.Click += GreetButton_Click;

            // Панель для истории приветствий
            historyPanel = new Panel
            {
                Location = new Point(50, 160),
                Size = new Size(350, 130),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label historyTitle = new Label
            {
                Text = "ИСТОРИЯ ПРИВЕТСТВИЙ:",
                Location = new Point(5, 5),
                Size = new Size(340, 20),
                Font = new Font("Arial", 9, FontStyle.Bold),
                ForeColor = Color.DarkRed
            };

            // Список для истории
            historyListBox = new ListBox
            {
                Location = new Point(5, 30),
                Size = new Size(340, 90),
                Font = new Font("Arial", 10),
                BackColor = Color.FromArgb(245, 245, 245),
                BorderStyle = BorderStyle.None
            };

            historyPanel.Controls.Add(historyTitle);
            historyPanel.Controls.Add(historyListBox);

            // Метка для текущего приветствия
            greetingLabel = new Label
            {
                Text = "Здесь будет приветствие...",
                Location = new Point(50, 310),
                Size = new Size(350, 40),
                Font = new Font("Arial", 12, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightYellow,
                ForeColor = Color.DarkBlue
            };

            // Добавление элементов на форму
            this.Controls.AddRange(new Control[] {
                titleLabel,
                instructionLabel,
                nameLabel,
                nameTextBox,
                greetButton,
                historyPanel,
                greetingLabel
            });
        }

        // МЕТОД 1: SayHelloTo - приветствие пользователя по имени
        private string SayHelloTo(string name)
        {
            // Формируем приветствие
            string greeting = $"Hello, {name}!";

            // Добавляем в историю
            historyListBox.Items.Add(greeting);

            // Прокручиваем список к последнему элементу
            if (historyListBox.Items.Count > 0)
                historyListBox.TopIndex = historyListBox.Items.Count - 1;

            return greeting;
        }

        // МЕТОД 2: Вспомогательный метод для проверки имени
        private bool IsValidName(string name)
        {
            return !string.IsNullOrWhiteSpace(name);
        }


        // Обработчик кнопки приветствия
        private void GreetButton_Click(object sender, EventArgs e)
        {
            string name = nameTextBox.Text.Trim();

            // Проверяем, что имя введено
            if (!IsValidName(name))
            {
                MessageBox.Show("Пожалуйста, введите имя!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Вызываем метод SayHelloTo с введенным именем
            string greeting = SayHelloTo(name);

            // Отображаем приветствие
            greetingLabel.Text = greeting;

            // Очищаем поле ввода
            nameTextBox.Clear();
            nameTextBox.Focus();
        }

        // Добавляем демонстрацию трех имен при загрузке формы


        // Обработчик нажатия Enter
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter && nameTextBox.Focused)
            {
                GreetButton_Click(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
