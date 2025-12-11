// FurnitureStoreApp/Views/LoginForm.cs
using FurnitureStoreApp.Helpers;
using FurnitureStoreApp.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FurnitureStoreApp.Views
{
    public class LoginForm : Form
    {
        private PlaceholderTextBox txtUsername;
        private PlaceholderTextBox txtPassword;
        private PlaceholderTextBox txtCaptcha;
        private Button btnLogin;
        private Button btnRegister;
        private Button btnRefreshCaptcha;
        private Button btnToggleSidebar;
        private Label lblTitle;
        private PictureBox pictureBox;
        private PictureBox captchaImage;
        private Timer clockTimer;
        private Label lblClock;
        private Label lblDate;
        private Panel mainPanel;
        private Panel leftPanel;
        private Panel rightPanel;
        private Panel formContainerPanel;

        private CaptchaService captchaService;
        private string currentCaptchaCode;
        private bool isSidebarCollapsed = false;
        private int sidebarExpandedWidth = 400;
        private int sidebarCollapsedWidth = 60;
        private Timer sidebarAnimationTimer;
        private int animationStep = 20;

        public LoginForm()
        {
            captchaService = new CaptchaService();
            InitializeComponents();
            SetupClock();
            SetupSidebarAnimation();
            GenerateNewCaptcha();
        }

        private void InitializeComponents()
        {
            // Настройка формы
            Text = "Вход - Мебельный магазин";
            Size = new Size(1200, 800);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(52, 73, 94);
            WindowState = FormWindowState.Maximized;

            // Основная панель
            mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BackColor = Color.White;

            // Левая панель (боковая панель)
            leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = sidebarExpandedWidth;
            leftPanel.BackColor = Color.FromArgb(52, 73, 94);
            leftPanel.Padding = new Padding(10);

            // Правая панель (основное содержание)
            rightPanel = new Panel();
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.BackColor = Color.White;

            // --- ЛЕВАЯ ПАНЕЛЬ ---
            // Кнопка сворачивания/разворачивания боковой панели
            btnToggleSidebar = new Button();
            btnToggleSidebar.Text = "◀";
            btnToggleSidebar.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btnToggleSidebar.ForeColor = Color.White;
            btnToggleSidebar.BackColor = Color.FromArgb(41, 128, 185);
            btnToggleSidebar.FlatStyle = FlatStyle.Flat;
            btnToggleSidebar.FlatAppearance.BorderSize = 0;
            btnToggleSidebar.Size = new Size(40, 40);
            btnToggleSidebar.Location = new Point(leftPanel.Width - 50, 10);
            btnToggleSidebar.Cursor = Cursors.Hand;
            btnToggleSidebar.Click += BtnToggleSidebar_Click;

            // Логотип
            pictureBox = new PictureBox();
            pictureBox.Size = new Size(200, 200);
            pictureBox.Location = new Point((sidebarExpandedWidth - 200) / 2, 80);
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.Image = CreateModernLogo();

            // Название магазина
            var lblStoreName = new Label();
            lblStoreName.Text = "МЕБЕЛЬНЫЙ РАЙ";
            lblStoreName.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            lblStoreName.ForeColor = Color.White;
            lblStoreName.TextAlign = ContentAlignment.MiddleCenter;
            lblStoreName.AutoSize = false;
            lblStoreName.Size = new Size(sidebarExpandedWidth - 20, 80);
            lblStoreName.Location = new Point(10, 300);

            // Слоган
            var lblSlogan = new Label();
            lblSlogan.Text = "Уют и комфорт в каждом доме";
            lblSlogan.Font = new Font("Segoe UI", 14, FontStyle.Italic);
            lblSlogan.ForeColor = Color.FromArgb(189, 195, 199);
            lblSlogan.TextAlign = ContentAlignment.MiddleCenter;
            lblSlogan.AutoSize = false;
            lblSlogan.Size = new Size(sidebarExpandedWidth - 20, 40);
            lblSlogan.Location = new Point(10, 390);

            // Информация (только при развернутой панели)
            var infoPanel = new Panel();
            infoPanel.Size = new Size(sidebarExpandedWidth - 20, 150);
            infoPanel.Location = new Point(10, 450);
            infoPanel.BackColor = Color.FromArgb(44, 62, 80);
            infoPanel.Tag = "infoPanel";

            var lblInfo = new Label();
            lblInfo.Text = "✓ Более 1000 товаров\n✓ Бесплатная доставка\n✓ Гарантия 2 года\n✓ 14 дней на возврат";
            lblInfo.Font = new Font("Segoe UI", 11);
            lblInfo.ForeColor = Color.White;
            lblInfo.TextAlign = ContentAlignment.MiddleLeft;
            lblInfo.AutoSize = false;
            lblInfo.Size = new Size(sidebarExpandedWidth - 40, 140);
            lblInfo.Location = new Point(15, 5);

            infoPanel.Controls.Add(lblInfo);

            leftPanel.Controls.Add(btnToggleSidebar);
            leftPanel.Controls.Add(pictureBox);
            leftPanel.Controls.Add(lblStoreName);
            leftPanel.Controls.Add(lblSlogan);
            leftPanel.Controls.Add(infoPanel);

            // --- ПРАВАЯ ПАНЕЛЬ ---
            // Контейнер для формы (центрируем)
            formContainerPanel = new Panel();
            formContainerPanel.Size = new Size(600, 700);
            formContainerPanel.BackColor = Color.Transparent;

            // Заголовок формы
            lblTitle = new Label();
            lblTitle.Text = "ВХОД В СИСТЕМУ";
            lblTitle.Font = new Font("Segoe UI", 36, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(600, 80);
            lblTitle.Location = new Point(0, 40);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Часы и дата
            var timePanel = new Panel();
            timePanel.Size = new Size(600, 60);
            timePanel.Location = new Point(0, 130);
            timePanel.BackColor = Color.Transparent;

            lblDate = new Label();
            lblDate.Font = new Font("Segoe UI", 14);
            lblDate.ForeColor = Color.FromArgb(127, 140, 141);
            lblDate.AutoSize = false;
            lblDate.Size = new Size(350, 40);
            lblDate.TextAlign = ContentAlignment.MiddleCenter;
            lblDate.Location = new Point(125, 10);

            lblClock = new Label();
            lblClock.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblClock.ForeColor = Color.FromArgb(52, 152, 219);
            lblClock.AutoSize = false;
            lblClock.Size = new Size(100, 40);
            lblClock.TextAlign = ContentAlignment.MiddleCenter;
            lblClock.Location = new Point(475, 10);

            timePanel.Controls.Add(lblDate);
            timePanel.Controls.Add(lblClock);

            // Панель формы входа
            var formPanel = new Panel();
            formPanel.Size = new Size(600, 580);
            formPanel.Location = new Point(0, 200);
            formPanel.BackColor = Color.FromArgb(255, 255, 255);
            formPanel.BorderStyle = BorderStyle.FixedSingle;
            formPanel.Padding = new Padding(40, 30, 40, 30);

            // --- ПОЛЯ ВВОДА С ПОДПИСЯМИ ---
            int currentTop = 20;

            // Поле "Имя пользователя" - ИСПРАВЛЕНО
            txtUsername = CreateLabeledInputField("Имя пользователя:", "👤", "Введите ваше имя пользователя", currentTop);
            currentTop += 80;

            // Поле "Пароль" - ИСПРАВЛЕНО
            txtPassword = CreateLabeledInputField("Пароль:", "🔒", "Введите ваш пароль", currentTop);
            txtPassword.PasswordChar = '*';
            currentTop += 80;

            // Капча
            var captchaPanel = CreateCaptchaPanel(currentTop);
            currentTop += 160;

            // Кнопка входа
            btnLogin = new Button();
            btnLogin.Text = "ВОЙТИ В СИСТЕМУ";
            btnLogin.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            btnLogin.BackColor = Color.FromArgb(52, 152, 219);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Size = new Size(520, 55);
            btnLogin.Location = new Point(0, currentTop);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += BtnLogin_Click;

            // Панель регистрации
            var registerPanel = new Panel();
            registerPanel.Size = new Size(520, 50);
            registerPanel.Location = new Point(0, currentTop + 70);
            registerPanel.BackColor = Color.Transparent;

            var lblRegisterText = new Label();
            lblRegisterText.Text = "Еще нет аккаунта?";
            lblRegisterText.Font = new Font("Segoe UI", 13);
            lblRegisterText.ForeColor = Color.Gray;
            lblRegisterText.AutoSize = true;
            lblRegisterText.Location = new Point(150, 15);

            btnRegister = new Button();
            btnRegister.Text = "СОЗДАТЬ АККАУНТ";
            btnRegister.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            btnRegister.ForeColor = Color.FromArgb(52, 152, 219);
            btnRegister.BackColor = Color.Transparent;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatAppearance.MouseDownBackColor = Color.FromArgb(240, 240, 240);
            btnRegister.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 245, 245);
            btnRegister.Size = new Size(200, 40);
            btnRegister.Location = new Point(320, 5);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.Click += BtnRegister_Click;

            // Добавление элементов на форму - ИСПРАВЛЕНО
            // Вместо добавления панелей, добавляем созданные текстовые поля напрямую
            var usernamePanel = CreateInputPanel("Имя пользователя:", "👤", "Введите ваше имя пользователя", 20);
            var passwordPanel = CreateInputPanel("Пароль:", "🔒", "Введите ваш пароль", 100);

            // Добавляем панели на форму
            formPanel.Controls.Add(usernamePanel);
            formPanel.Controls.Add(passwordPanel);
            formPanel.Controls.Add(captchaPanel);
            formPanel.Controls.Add(btnLogin);
            formPanel.Controls.Add(registerPanel);
            registerPanel.Controls.Add(lblRegisterText);
            registerPanel.Controls.Add(btnRegister);

            // Добавление элементов в контейнер
            formContainerPanel.Controls.Add(lblTitle);
            formContainerPanel.Controls.Add(timePanel);
            formContainerPanel.Controls.Add(formPanel);

            // Центрируем контейнер на правой панели
            formContainerPanel.Location = new Point(
                (rightPanel.Width - formContainerPanel.Width) / 2,
                Math.Max(20, (rightPanel.Height - formContainerPanel.Height) / 2)
            );

            // Добавление контейнера на правую панель
            rightPanel.Controls.Add(formContainerPanel);

            // Добавление панелей на главную панель
            mainPanel.Controls.Add(leftPanel);
            mainPanel.Controls.Add(rightPanel);

            // Добавление главной панели на форму
            Controls.Add(mainPanel);

            // Обработчик изменения размера формы
            this.Resize += LoginForm_Resize;
        }

        // ИСПРАВЛЕННЫЙ МЕТОД: возвращает TextBox вместо Panel
        private PlaceholderTextBox CreateLabeledInputField(string labelText, string icon, string placeholder, int top)
        {
            var textBox = new PlaceholderTextBox();
            textBox.Font = new Font("Segoe UI", 14);
            textBox.Size = new Size(520, 45);
            textBox.Location = new Point(0, top + 30); // Добавляем отступ для подписи
            textBox.PlaceholderText = placeholder;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = Color.FromArgb(250, 250, 250);

            return textBox;
        }

        // НОВЫЙ МЕТОД: создает полную панель с подписью и полем ввода
        private Panel CreateInputPanel(string labelText, string icon, string placeholder, int top)
        {
            var panel = new Panel();
            panel.Size = new Size(520, 70);
            panel.Location = new Point(0, top);
            panel.BackColor = Color.Transparent;

            // Подпись к полю
            var lblField = new Label();
            lblField.Text = labelText;
            lblField.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblField.ForeColor = Color.FromArgb(44, 62, 80);
            lblField.AutoSize = true;
            lblField.Location = new Point(0, 5);

            // Панель для поля ввода
            var inputPanel = new Panel();
            inputPanel.Size = new Size(520, 45);
            inputPanel.Location = new Point(0, 30);
            inputPanel.BackColor = Color.Transparent;

            // Иконка
            var lblIcon = new Label();
            lblIcon.Text = icon;
            lblIcon.Font = new Font("Segoe UI", 16);
            lblIcon.ForeColor = Color.FromArgb(52, 152, 219);
            lblIcon.Size = new Size(45, 45);
            lblIcon.Location = new Point(0, 0);
            lblIcon.TextAlign = ContentAlignment.MiddleCenter;

            // Текстовое поле
            var textBox = new PlaceholderTextBox();
            textBox.Font = new Font("Segoe UI", 14);
            textBox.Size = new Size(470, 45);
            textBox.Location = new Point(50, 0);
            textBox.PlaceholderText = placeholder;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = Color.FromArgb(250, 250, 250);

            // Присваиваем текстовые поля полям класса
            if (labelText.Contains("Имя"))
                txtUsername = textBox;
            else if (labelText.Contains("Пароль"))
                txtPassword = textBox;

            inputPanel.Controls.Add(lblIcon);
            inputPanel.Controls.Add(textBox);

            panel.Controls.Add(lblField);
            panel.Controls.Add(inputPanel);

            return panel;
        }

        private Panel CreateCaptchaPanel(int top)
        {
            var panel = new Panel();
            panel.Size = new Size(520, 180); // Увеличиваем высоту на 30px
            panel.Location = new Point(0, top);
            panel.BackColor = Color.Transparent;

            // Заголовок капчи
            var lblCaptchaTitle = new Label();
            lblCaptchaTitle.Text = "Подтверждение безопасности:";
            lblCaptchaTitle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblCaptchaTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblCaptchaTitle.AutoSize = true;
            lblCaptchaTitle.Location = new Point(0, 5);

            var lblCaptchaHint = new Label();
            lblCaptchaHint.Text = "Введите символы, которые вы видите на изображении";
            lblCaptchaHint.Font = new Font("Segoe UI", 10);
            lblCaptchaHint.ForeColor = Color.Gray;
            lblCaptchaHint.AutoSize = true;
            lblCaptchaHint.Location = new Point(0, 30);

            // Панель для капчи
            var captchaImagePanel = new Panel();
            captchaImagePanel.Size = new Size(400, 70);
            captchaImagePanel.Location = new Point(0, 55);
            captchaImagePanel.BorderStyle = BorderStyle.FixedSingle;
            captchaImagePanel.BackColor = Color.White;

            captchaImage = new PictureBox();
            captchaImage.Size = new Size(398, 68);
            captchaImage.Location = new Point(1, 1);
            captchaImage.SizeMode = PictureBoxSizeMode.StretchImage;

            // Кнопка обновления капчи
            btnRefreshCaptcha = new Button();
            btnRefreshCaptcha.Text = "🔄 Обновить код";
            btnRefreshCaptcha.Font = new Font("Segoe UI", 10);
            btnRefreshCaptcha.BackColor = Color.FromArgb(52, 152, 219);
            btnRefreshCaptcha.ForeColor = Color.White;
            btnRefreshCaptcha.FlatStyle = FlatStyle.Flat;
            btnRefreshCaptcha.FlatAppearance.BorderSize = 0;
            btnRefreshCaptcha.Size = new Size(120, 35);
            btnRefreshCaptcha.Location = new Point(410, 55);
            btnRefreshCaptcha.Cursor = Cursors.Hand;
            btnRefreshCaptcha.Click += (s, e) => GenerateNewCaptcha();

            // Поле для ввода капчи - УВЕЛИЧИВАЕМ ВЫСОТУ И ДОБАВЛЯЕМ ОТСТУП
            txtCaptcha = new PlaceholderTextBox();
            txtCaptcha.Font = new Font("Segoe UI", 14);
            txtCaptcha.Size = new Size(520, 55); // Увеличиваем высоту
            txtCaptcha.Location = new Point(0, 130); // Добавляем отступ сверху (было 100)
            txtCaptcha.PlaceholderText = "Введите код с картинки";
            txtCaptcha.TextAlign = HorizontalAlignment.Center;
            txtCaptcha.BorderStyle = BorderStyle.FixedSingle;
            txtCaptcha.BackColor = Color.FromArgb(250, 250, 250);
            txtCaptcha.Margin = new Padding(0, 20, 0, 0); // Добавляем верхний margin

            // Подсказка под полем капчи
            var lblCaptchaNote = new Label();
            lblCaptchaNote.Text = "Введите символы с изображения выше (без пробелов)";
            lblCaptchaNote.Font = new Font("Segoe UI", 9);
            lblCaptchaNote.ForeColor = Color.FromArgb(127, 140, 141);
            lblCaptchaNote.AutoSize = true;
            lblCaptchaNote.Location = new Point(0, 190);

            captchaImagePanel.Controls.Add(captchaImage);
            panel.Controls.Add(lblCaptchaTitle);
            panel.Controls.Add(lblCaptchaHint);
            panel.Controls.Add(captchaImagePanel);
            panel.Controls.Add(btnRefreshCaptcha);
            panel.Controls.Add(txtCaptcha);
            panel.Controls.Add(lblCaptchaNote);

            return panel;
        }

        private void SetupSidebarAnimation()
        {
            sidebarAnimationTimer = new Timer();
            sidebarAnimationTimer.Interval = 10;
            sidebarAnimationTimer.Tick += SidebarAnimationTimer_Tick;
        }

        private void SidebarAnimationTimer_Tick(object sender, EventArgs e)
        {
            if (isSidebarCollapsed)
            {
                // Сворачиваем
                if (leftPanel.Width > sidebarCollapsedWidth)
                {
                    leftPanel.Width -= animationStep;
                    UpdateSidebarControls();
                }
                else
                {
                    leftPanel.Width = sidebarCollapsedWidth;
                    sidebarAnimationTimer.Stop();
                    UpdateSidebarControls();
                }
            }
            else
            {
                // Разворачиваем
                if (leftPanel.Width < sidebarExpandedWidth)
                {
                    leftPanel.Width += animationStep;
                    UpdateSidebarControls();
                }
                else
                {
                    leftPanel.Width = sidebarExpandedWidth;
                    sidebarAnimationTimer.Stop();
                    UpdateSidebarControls();
                }
            }
        }

        private void UpdateSidebarControls()
        {
            bool showContent = leftPanel.Width > 100;

            // Обновляем видимость элементов боковой панели
            foreach (Control control in leftPanel.Controls)
            {
                if (control == btnToggleSidebar) continue;

                if (showContent)
                {
                    // Показываем содержимое
                    control.Visible = true;
                    if (control is Label label)
                    {
                        label.TextAlign = ContentAlignment.MiddleCenter;
                    }
                }
                else
                {
                    // Скрываем все, кроме логотипа (в уменьшенном виде)
                    if (control == pictureBox)
                    {
                        control.Visible = true;
                        control.Size = new Size(40, 40);
                        control.Location = new Point(10, 60);
                    }
                    else
                    {
                        control.Visible = false;
                    }
                }
            }

            // Обновляем позицию кнопки сворачивания
            btnToggleSidebar.Location = new Point(leftPanel.Width - 50, 10);
            btnToggleSidebar.Text = isSidebarCollapsed ? "▶" : "◀";
        }

        private void BtnToggleSidebar_Click(object sender, EventArgs e)
        {
            isSidebarCollapsed = !isSidebarCollapsed;
            sidebarAnimationTimer.Start();
        }

        private void LoginForm_Resize(object sender, EventArgs e)
        {
            // Центрируем форму при изменении размера
            if (formContainerPanel != null && rightPanel != null)
            {
                formContainerPanel.Location = new Point(
                    Math.Max(20, (rightPanel.Width - formContainerPanel.Width) / 2),
                    Math.Max(20, (rightPanel.Height - formContainerPanel.Height) / 2)
                );
            }
        }

        private System.Drawing.Image CreateModernLogo()
        {
            var bmp = new Bitmap(200, 200);
            using (var g = System.Drawing.Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // Синий круг с градиентом
                var gradientBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new Rectangle(0, 0, 200, 200),
                    Color.FromArgb(41, 128, 185),
                    Color.FromArgb(52, 152, 219),
                    System.Drawing.Drawing2D.LinearGradientMode.Vertical);

                g.FillEllipse(gradientBrush, 0, 0, 200, 200);

                // Белая мебель
                using (var brush = new SolidBrush(Color.White))
                {
                    // Стилизованное кресло
                    g.FillRectangle(brush, 50, 70, 100, 50);
                    g.FillRectangle(brush, 75, 40, 50, 35);
                }

                // Буква М
                using (var font = new Font("Arial", 60, FontStyle.Bold))
                {
                    g.DrawString("M", font, Brushes.White, 55, 60);
                }
            }
            return bmp;
        }

        private void GenerateNewCaptcha()
        {
            currentCaptchaCode = captchaService.GenerateCaptchaCode();
            var captchaImageSize = new Size(398, 68);
            captchaImage.Image = captchaService.GenerateCaptchaImage(currentCaptchaCode, captchaImageSize.Width, captchaImageSize.Height);
        }

        private void SetupClock()
        {
            clockTimer = new Timer();
            clockTimer.Interval = 1000;
            clockTimer.Tick += (s, e) =>
            {
                lblClock.Text = DateTime.Now.ToString("HH:mm");
                lblDate.Text = DateTime.Now.ToString("dd MMMM yyyy");
            };
            clockTimer.Start();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            var authService = AuthService.Instance;

            // Получаем реальные значения (без placeholder)
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            string captcha = txtCaptcha.Text;

            // Проверка заполнения полей
            if (string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(captcha))
            {
                MessageBox.Show("Заполните все поля", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка капчи
            if (captcha.ToUpper() != currentCaptchaCode.ToUpper())
            {
                MessageBox.Show("Неверный код с картинки", "Ошибка капчи",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                GenerateNewCaptcha();
                txtCaptcha.Text = "";
                txtCaptcha.Focus();
                return;
            }

            // Аутентификация
            if (authService.Login(username, password))
            {
                MessageBox.Show($"Добро пожаловать, {authService.CurrentUser.Username}!",
                    "Успешный вход", MessageBoxButtons.OK, MessageBoxIcon.Information);

                var mainForm = new MainForm();
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Неверные учетные данные", "Ошибка входа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                GenerateNewCaptcha();
                txtCaptcha.Text = "";
                txtCaptcha.Focus();
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            var registerForm = new RegisterFormWithSidebar(); // Используем новую форму
            registerForm.ShowDialog();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            // Останавливаем таймеры
            if (clockTimer != null)
                clockTimer.Stop();

            if (sidebarAnimationTimer != null)
                sidebarAnimationTimer.Stop();
        }
    }
}