// FurnitureStoreApp/Views/RegisterForm.cs
using FurnitureStoreApp.Helpers;
using FurnitureStoreApp.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FurnitureStoreApp.Views
{
    public class RegisterForm : Form
    {
        private PlaceholderTextBox txtUsername;
        private PlaceholderTextBox txtPassword;
        private PlaceholderTextBox txtConfirmPassword;
        private PlaceholderTextBox txtEmail;
        private Button btnRegister;
        private Button btnCancel;
        private PictureBox pictureBox;

        public RegisterForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            Text = "Регистрация - Мебельный магазин";
            Size = new Size(600, 500);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(240, 240, 240);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            // Панель с логотипом
            var leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = 250;
            leftPanel.BackColor = Color.FromArgb(52, 73, 94);

            pictureBox = new PictureBox();
            pictureBox.Size = new Size(150, 150);
            pictureBox.Location = new Point(50, 100);
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.Image = CreateLogo();

            var lblWelcome = new Label();
            lblWelcome.Text = "СТАНЬТЕ\nНАШИМ\nКЛИЕНТОМ";
            lblWelcome.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            lblWelcome.AutoSize = false;
            lblWelcome.Size = new Size(200, 150);
            lblWelcome.Location = new Point(25, 260);

            leftPanel.Controls.Add(pictureBox);
            leftPanel.Controls.Add(lblWelcome);

            // Панель формы
            var rightPanel = new Panel();
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.BackColor = Color.White;
            rightPanel.Padding = new Padding(40);

            var lblTitle = new Label();
            lblTitle.Text = "СОЗДАНИЕ АККАУНТА";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(80, 30);

            // Поля формы
            int top = 100;
            int spacing = 60;

            txtUsername = CreateFormField("👤", "Имя пользователя", ref top);
            top += spacing;

            txtEmail = CreateFormField("📧", "Email", ref top);
            top += spacing;

            txtPassword = CreateFormField("🔒", "Пароль", ref top);
            txtPassword.PasswordChar = '*';
            top += spacing;

            txtConfirmPassword = CreateFormField("🔒", "Подтвердите пароль", ref top);
            txtConfirmPassword.PasswordChar = '*';
            top += 20;

            // Валидация пароля
            var lblPasswordHint = new Label();
            lblPasswordHint.Text = "Пароль должен содержать не менее 6 символов";
            lblPasswordHint.Font = new Font("Segoe UI", 8);
            lblPasswordHint.ForeColor = Color.Gray;
            lblPasswordHint.AutoSize = true;
            lblPasswordHint.Location = new Point(50, top);
            top += 30;

            // Кнопки
            var buttonsPanel = new Panel();
            buttonsPanel.Size = new Size(300, 50);
            buttonsPanel.Location = new Point(0, top);

            btnRegister = new Button();
            btnRegister.Text = "ЗАРЕГИСТРИРОВАТЬСЯ";
            btnRegister.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnRegister.BackColor = Color.FromArgb(46, 204, 113);
            btnRegister.ForeColor = Color.White;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Size = new Size(300, 45);
            btnRegister.Location = new Point(0, 0);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.Click += BtnRegister_Click;

            btnCancel = new Button();
            btnCancel.Text = "Отмена";
            btnCancel.Font = new Font("Segoe UI", 10);
            btnCancel.ForeColor = Color.FromArgb(127, 140, 141);
            btnCancel.BackColor = Color.Transparent;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 245, 245);
            btnCancel.Size = new Size(300, 30);
            btnCancel.Location = new Point(0, 50);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => this.Close();

            buttonsPanel.Controls.Add(btnRegister);
            buttonsPanel.Controls.Add(btnCancel);

            rightPanel.Controls.Add(lblTitle);
            rightPanel.Controls.Add(txtUsername);
            rightPanel.Controls.Add(txtEmail);
            rightPanel.Controls.Add(txtPassword);
            rightPanel.Controls.Add(txtConfirmPassword);
            rightPanel.Controls.Add(lblPasswordHint);
            rightPanel.Controls.Add(buttonsPanel);

            // Добавление панелей
            Controls.Add(leftPanel);
            Controls.Add(rightPanel);
        }

        private PlaceholderTextBox CreateFormField(string icon, string placeholder, ref int top)
        {
            var panel = new Panel();
            panel.Size = new Size(300, 50);
            panel.Location = new Point(0, top);

            // Иконка
            var lblIcon = new Label();
            lblIcon.Text = icon;
            lblIcon.Font = new Font("Segoe UI", 16);
            lblIcon.ForeColor = Color.FromArgb(52, 152, 219);
            lblIcon.Size = new Size(40, 40);
            lblIcon.Location = new Point(0, 5);
            lblIcon.TextAlign = ContentAlignment.MiddleCenter;

            // Текстовое поле
            var textBox = new PlaceholderTextBox();
            textBox.Font = new Font("Segoe UI", 12);
            textBox.Size = new Size(260, 40);
            textBox.Location = new Point(40, 5);
            textBox.PlaceholderText = placeholder;
            textBox.BorderStyle = BorderStyle.FixedSingle;

            panel.Controls.Add(lblIcon);
            panel.Controls.Add(textBox);

            return textBox;
        }

        private Image CreateLogo()
        {
            var bmp = new Bitmap(150, 150);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // Синий круг
                using (var brush = new SolidBrush(Color.FromArgb(41, 128, 185)))
                {
                    g.FillEllipse(brush, 0, 0, 150, 150);
                }

                // Белая иконка пользователя
                using (var brush = new SolidBrush(Color.White))
                {
                    // Голова
                    g.FillEllipse(brush, 50, 30, 50, 50);

                    // Тело
                    g.FillRectangle(brush, 50, 80, 50, 50);

                    // Плечи
                    g.FillEllipse(brush, 40, 75, 20, 20);
                    g.FillEllipse(brush, 90, 75, 20, 20);
                }

                // Плюсик
                using (var pen = new Pen(Color.White, 4))
                {
                    g.DrawLine(pen, 125, 60, 145, 60);
                    g.DrawLine(pen, 135, 50, 135, 70);
                }
            }
            return bmp;
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            var authService = AuthService.Instance;

            // Валидация
            if (string.IsNullOrEmpty(txtUsername.Text) ||
                string.IsNullOrEmpty(txtPassword.Text) ||
                string.IsNullOrEmpty(txtConfirmPassword.Text) ||
                string.IsNullOrEmpty(txtEmail.Text))
            {
                MessageBox.Show("Заполните все поля", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать не менее 6 символов", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Пароли не совпадают", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("Введите корректный email", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (authService.Register(txtUsername.Text, txtPassword.Text, txtEmail.Text))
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
    }
}