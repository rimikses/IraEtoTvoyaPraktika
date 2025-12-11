// FurnitureStoreApp/Views/CheckoutForm.cs
using FurnitureStoreApp.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FurnitureStoreApp.Views
{
    public class CheckoutForm : Form
    {
        private CartService cartService;
        private TextBox txtAddress;
        private TextBox txtPhone;
        private TextBox txtNotes;
        private Label lblTotal;
        private Button btnConfirm;
        private Button btnCancel;

        public CheckoutForm(CartService cartService)
        {
            this.cartService = cartService;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            Text = "Оформление заказа";
            Size = new Size(500, 400);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(240, 240, 240);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var lblTitle = new Label();
            lblTitle.Text = "ОФОРМЛЕНИЕ ЗАКАЗА";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(150, 20);

            // Адрес доставки
            var lblAddress = new Label();
            lblAddress.Text = "Адрес доставки:";
            lblAddress.Font = new Font("Segoe UI", 10);
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(50, 70);

            txtAddress = new TextBox();
            txtAddress.Font = new Font("Segoe UI", 10);
            txtAddress.Location = new Point(50, 95);
            txtAddress.Size = new Size(400, 25);
            txtAddress.Multiline = true;
            txtAddress.Height = 60;

            // Телефон
            var lblPhone = new Label();
            lblPhone.Text = "Телефон:";
            lblPhone.Font = new Font("Segoe UI", 10);
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(50, 170);

            txtPhone = new TextBox();
            txtPhone.Font = new Font("Segoe UI", 10);
            txtPhone.Location = new Point(50, 195);
            txtPhone.Size = new Size(400, 25);

            // Примечания
            var lblNotes = new Label();
            lblNotes.Text = "Примечания к заказу:";
            lblNotes.Font = new Font("Segoe UI", 10);
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(50, 230);

            txtNotes = new TextBox();
            txtNotes.Font = new Font("Segoe UI", 10);
            txtNotes.Location = new Point(50, 255);
            txtNotes.Size = new Size(400, 25);
            txtNotes.Multiline = true;
            txtNotes.Height = 60;

            // Итого
            var totalPanel = new Panel();
            totalPanel.Location = new Point(50, 330);
            totalPanel.Size = new Size(400, 30);
            totalPanel.BackColor = Color.FromArgb(245, 245, 245);
            totalPanel.BorderStyle = BorderStyle.FixedSingle;

            var lblTotalText = new Label();
            lblTotalText.Text = "Итого к оплате:";
            lblTotalText.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblTotalText.AutoSize = true;
            lblTotalText.Location = new Point(10, 5);

            lblTotal = new Label();
            lblTotal.Text = $"{cartService.GetTotalAmount():C}";
            lblTotal.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(46, 204, 113);
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(300, 3);

            totalPanel.Controls.Add(lblTotalText);
            totalPanel.Controls.Add(lblTotal);

            // Кнопки
            btnConfirm = new Button();
            btnConfirm.Text = "Подтвердить заказ";
            btnConfirm.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnConfirm.BackColor = Color.FromArgb(46, 204, 113);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.Size = new Size(180, 45);
            btnConfirm.Location = new Point(80, 370);
            btnConfirm.Cursor = Cursors.Hand;
            btnConfirm.Click += BtnConfirm_Click;

            btnCancel = new Button();
            btnCancel.Text = "Отмена";
            btnCancel.Font = new Font("Segoe UI", 12);
            btnCancel.BackColor = Color.FromArgb(231, 76, 60);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Size = new Size(180, 45);
            btnCancel.Location = new Point(280, 370);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => this.Close();

            Controls.Add(lblTitle);
            Controls.Add(lblAddress);
            Controls.Add(txtAddress);
            Controls.Add(lblPhone);
            Controls.Add(txtPhone);
            Controls.Add(lblNotes);
            Controls.Add(txtNotes);
            Controls.Add(totalPanel);
            Controls.Add(btnConfirm);
            Controls.Add(btnCancel);
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Введите адрес доставки", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Введите номер телефона", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Здесь можно добавить сохранение заказа в базу данных
            var result = MessageBox.Show(
                $"Заказ на сумму {cartService.GetTotalAmount():C} будет оформлен.\n\n" +
                $"Адрес доставки: {txtAddress.Text}\n" +
                $"Телефон: {txtPhone.Text}\n\n" +
                "Подтвердить оформление заказа?",
                "Подтверждение заказа",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Заказ успешно оформлен! Спасибо за покупку!",
                    "Заказ оформлен", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cartService.ClearCart();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}