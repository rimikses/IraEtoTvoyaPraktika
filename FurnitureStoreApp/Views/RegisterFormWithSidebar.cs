using FurnitureStoreApp.Helpers;
using FurnitureStoreApp.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FurnitureStoreApp.Views
{
    public class RegisterFormWithSidebar : Form
    {
        private PlaceholderTextBox txtUsername;
        private PlaceholderTextBox txtPassword;
        private PlaceholderTextBox txtConfirmPassword;
        private PlaceholderTextBox txtEmail;
        private Button btnRegister;
        private Button btnCancel;
        private Button btnToggleSidebar;
        private PictureBox pictureBox;
        private Panel mainPanel;
        private Panel leftPanel;
        private Panel rightPanel;
        private Panel formContainerPanel;
        private Label lblClock;
        private Label lblDate;
        private Timer clockTimer;

        private CaptchaService captchaService;
        private string currentCaptchaCode;
        private PictureBox captchaImage;
        private PlaceholderTextBox txtCaptcha;
        private Button btnRefreshCaptcha;

        private bool isSidebarCollapsed = false;
        private int sidebarExpandedWidth = 400;
        private int sidebarCollapsedWidth = 60;
        private Timer sidebarAnimationTimer;
        private int animationStep = 20;

        public RegisterFormWithSidebar()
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
            Text = "Регистрация - Мебельный магазин";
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
            lblSlogan.Text = "Создайте свой аккаунт";
            lblSlogan.Font = new Font("Segoe UI", 14, FontStyle.Italic);
            lblSlogan.ForeColor = Color.FromArgb(189, 195, 199);
            lblSlogan.TextAlign = ContentAlignment.MiddleCenter;
            lblSlogan.AutoSize = false;
            lblSlogan.Size = new Size(sidebarExpandedWidth - 20, 40);
            lblSlogan.Location = new Point(10, 390);

            // Преимущества регистрации
            var benefitsPanel = new Panel();
            benefitsPanel.Size = new Size(sidebarExpandedWidth - 20, 200);
            benefitsPanel.Location = new Point(10, 450);
            benefitsPanel.BackColor = Color.FromArgb(44, 62, 80);
            benefitsPanel.Tag = "benefitsPanel";

            var lblBenefits = new Label();
            lblBenefits.Text = "✓ Быстрое оформление заказов\n✓ Отслеживание доставки\n✓ История покупок\n✓ Специальные предложения\n✓ Уведомления о скидках";
            lblBenefits.Font = new Font("Segoe UI", 11);
            lblBenefits.ForeColor = Color.White;
            lblBenefits.TextAlign = ContentAlignment.MiddleLeft;
            lblBenefits.AutoSize = false;
            lblBenefits.Size = new Size(sidebarExpandedWidth - 40, 190);
            lblBenefits.Location = new Point(15, 5);

            benefitsPanel.Controls.Add(lblBenefits);

            leftPanel.Controls.Add(btnToggleSidebar);
            leftPanel.Controls.Add(pictureBox);
            leftPanel.Controls.Add(lblStoreName);
            leftPanel.Controls.Add(lblSlogan);
            leftPanel.Controls.Add(benefitsPanel);

            // --- ПРАВАЯ ПАНЕЛЬ ---
            // Контейнер для формы (центрируем)
            formContainerPanel = new Panel();
            formContainerPanel.Size = new Size(600, 750);
            formContainerPanel.BackColor = Color.Transparent;

            // Заголовок формы
            var lblTitle = new Label();
            lblTitle.Text = "СОЗДАНИЕ АККАУНТА";
            lblTitle.Font = new Font("Segoe UI", 36, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(600, 80);
            lblTitle.Location = new Point(0, 20);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Часы и дата
            var timePanel = new Panel();
            timePanel.Size = new Size(600, 60);
            timePanel.Location = new Point(0, 110);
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

            // Панель формы регистрации
            var formPanel = new Panel();
            formPanel.Size = new Size(600, 650);
            formPanel.Location = new Point(0, 180);
            formPanel.BackColor = Color.FromArgb(255, 255, 255);
            formPanel.BorderStyle = BorderStyle.FixedSingle;
            formPanel.Padding = new Padding(40, 30, 40, 30);

            int currentTop = 0;

            // Поля ввода
            var usernamePanel = CreateInputPanel("Имя пользователя:", "👤", "Введите имя пользователя", currentTop);
            currentTop += 80;

            var emailPanel = CreateInputPanel("Email:", "📧", "Введите ваш email", currentTop);
            currentTop += 80;

            var passwordPanel = CreateInputPanel("Пароль:", "🔒", "Введите пароль", currentTop);
            ((PlaceholderTextBox)passwordPanel.Controls[1].Controls[1]).PasswordChar = '*';
            currentTop += 80;

            var confirmPasswordPanel = CreateInputPanel("Подтверждение:", "🔒", "Повторите пароль", currentTop);
            ((PlaceholderTextBox)confirmPasswordPanel.Controls[1].Controls[1]).PasswordChar = '*';
            currentTop += 100;

            // Капча
            var captchaPanel = CreateCaptchaPanel(currentTop);
            currentTop += 160;

            // Подсказка для пароля
            var lblPasswordHint = new Label();
            lblPasswordHint.Text = "Пароль должен содержать не менее 6 символов";
            lblPasswordHint.Font = new Font("Segoe UI", 9);
            lblPasswordHint.ForeColor = Color.Gray;
            lblPasswordHint.AutoSize = true;
            lblPasswordHint.Location = new Point(0, currentTop);
            currentTop += 30;

            // Кнопка регистрации
            btnRegister = new Button();
            btnRegister.Text = "СОЗДАТЬ АККАУНТ";
            btnRegister.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            btnRegister.BackColor = Color.FromArgb(46, 204, 113);
            btnRegister.ForeColor = Color.White;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Size = new Size(520, 55);
            btnRegister.Location = new Point(0, currentTop);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.Click += BtnRegister_Click;
            currentTop += 70;

            // Кнопка отмены
            btnCancel = new Button();
            btnCancel.Text = "НАЗАД К ВХОДУ";
            btnCancel.Font = new Font("Segoe UI", 14);
            btnCancel.ForeColor = Color.FromArgb(127, 140, 141);
            btnCancel.BackColor = Color.Transparent;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Size = new Size(520, 40);
            btnCancel.Location = new Point(0, currentTop);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => this.Close();

            // Добавление элементов на форму
            formPanel.Controls.Add(usernamePanel);
            formPanel.Controls.Add(emailPanel);
            formPanel.Controls.Add(passwordPanel);
            formPanel.Controls.Add(confirmPasswordPanel);
            formPanel.Controls.Add(captchaPanel);
            formPanel.Controls.Add(lblPasswordHint);
            formPanel.Controls.Add(btnRegister);
            formPanel.Controls.Add(btnCancel);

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
            this.Resize += RegisterForm_Resize;
        }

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
            else if (labelText.Contains("Email"))
                txtEmail = textBox;
            else if (labelText.Contains("Пароль") && !labelText.Contains("Подтверждение"))
                txtPassword = textBox;
            else if (labelText.Contains("Подтверждение"))
                txtConfirmPassword = textBox;

            inputPanel.Controls.Add(lblIcon);
            inputPanel.Controls.Add(textBox);

            panel.Controls.Add(lblField);
            panel.Controls.Add(inputPanel);

            return panel;
        }

        private Panel CreateCaptchaPanel(int top)
        {
            var panel = new Panel();
            panel.Size = new Size(520, 180); // Увеличиваем высоту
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
            txtCaptcha.Location = new Point(0, 130); // Добавляем отступ сверху
            txtCaptcha.PlaceholderText = "Введите код с картинки";
            txtCaptcha.TextAlign = HorizontalAlignment.Center;
            txtCaptcha.BorderStyle = BorderStyle.FixedSingle;
            txtCaptcha.BackColor = Color.FromArgb(250, 250, 250);
            txtCaptcha.Margin = new Padding(0, 20, 0, 0);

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

        private void RegisterForm_Resize(object sender, EventArgs e)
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

                // Белая иконка пользователя
                using (var brush = new SolidBrush(Color.White))
                {
                    // Голова
                    g.FillEllipse(brush, 75, 50, 50, 50);

                    // Тело
                    g.FillRectangle(brush, 75, 100, 50, 50);

                    // Плюсик рядом
                    g.DrawString("+", new Font("Arial", 40, FontStyle.Bold), brush, 140, 60);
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

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            var authService = AuthService.Instance;

            // Получаем реальные значения (без placeholder)
            string username = txtUsername.Text;
            string email = txtEmail.Text;
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string captcha = txtCaptcha.Text;

            // Валидация
            if (string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(confirmPassword) ||
                string.IsNullOrEmpty(email) ||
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

            if (password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать не менее 6 символов", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Введите корректный email", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (authService.Register(username, password, email))
            {
                MessageBox.Show("Регистрация прошла успешно! Теперь войдите в систему.",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Пользователь с таким именем уже существует",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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