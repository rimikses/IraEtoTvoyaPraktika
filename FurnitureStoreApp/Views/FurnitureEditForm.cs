// FurnitureStoreApp/Views/FurnitureEditForm.cs
using FurnitureStoreApp.Helpers;
using FurnitureStoreApp.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FurnitureStoreApp.Views
{
    public class FurnitureEditForm : Form
    {
        private PlaceholderTextBox txtName;
        private PlaceholderTextBox txtDescription;
        private ComboBox cmbCategory;
        private NumericUpDown numPrice;
        private NumericUpDown numStock;
        private PlaceholderTextBox txtDimensions;
        private PlaceholderTextBox txtMaterial;
        private CheckBox chkAvailable;
        private Button btnSave;
        private Button btnCancel;

        public Furniture Furniture { get; private set; }

        public FurnitureEditForm(Furniture furniture)
        {
            Furniture = furniture ?? new Furniture();
            InitializeComponents();
            LoadFurnitureData();
        }

        private void InitializeComponents()
        {
            Text = Furniture.Id > 0 ? "Редактирование товара" : "Добавление товара";
            Size = new Size(400, 500);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(240, 240, 240);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var lblTitle = new Label();
            lblTitle.Text = Text;
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 20);

            // Название
            var lblName = new Label();
            lblName.Text = "Название:";
            lblName.Font = new Font("Segoe UI", 10);
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 60);

            txtName = new PlaceholderTextBox();
            txtName.Font = new Font("Segoe UI", 10);
            txtName.Location = new Point(150, 57);
            txtName.Size = new Size(220, 25);
            txtName.PlaceholderText = "Введите название товара";

            // Описание
            var lblDescription = new Label();
            lblDescription.Text = "Описание:";
            lblDescription.Font = new Font("Segoe UI", 10);
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(20, 100);

            txtDescription = new PlaceholderTextBox();
            txtDescription.Font = new Font("Segoe UI", 10);
            txtDescription.Multiline = true;
            txtDescription.Location = new Point(150, 97);
            txtDescription.Size = new Size(220, 60);
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.PlaceholderText = "Введите описание товара";

            // Категория
            var lblCategory = new Label();
            lblCategory.Text = "Категория:";
            lblCategory.Font = new Font("Segoe UI", 10);
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(20, 170);

            cmbCategory = new ComboBox();
            cmbCategory.Font = new Font("Segoe UI", 10);
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Location = new Point(150, 167);
            cmbCategory.Size = new Size(220, 25);

            foreach (FurnitureCategory category in Enum.GetValues(typeof(FurnitureCategory)))
            {
                cmbCategory.Items.Add(category);
            }

            // Цена
            var lblPrice = new Label();
            lblPrice.Text = "Цена:";
            lblPrice.Font = new Font("Segoe UI", 10);
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(20, 210);

            numPrice = new NumericUpDown();
            numPrice.Font = new Font("Segoe UI", 10);
            numPrice.Location = new Point(150, 207);
            numPrice.Size = new Size(220, 25);
            numPrice.DecimalPlaces = 2;
            numPrice.Minimum = 0;
            numPrice.Maximum = 1000000;
            numPrice.Increment = 100;

            // Количество
            var lblStock = new Label();
            lblStock.Text = "Количество:";
            lblStock.Font = new Font("Segoe UI", 10);
            lblStock.AutoSize = true;
            lblStock.Location = new Point(20, 250);

            numStock = new NumericUpDown();
            numStock.Font = new Font("Segoe UI", 10);
            numStock.Location = new Point(150, 247);
            numStock.Size = new Size(220, 25);
            numStock.Minimum = 0;
            numStock.Maximum = 10000;
            numStock.Increment = 1;

            // Габариты
            var lblDimensions = new Label();
            lblDimensions.Text = "Габариты:";
            lblDimensions.Font = new Font("Segoe UI", 10);
            lblDimensions.AutoSize = true;
            lblDimensions.Location = new Point(20, 290);

            txtDimensions = new PlaceholderTextBox();
            txtDimensions.Font = new Font("Segoe UI", 10);
            txtDimensions.Location = new Point(150, 287);
            txtDimensions.Size = new Size(220, 25);
            txtDimensions.PlaceholderText = "ШхВхГ (см)";

            // Материал
            var lblMaterial = new Label();
            lblMaterial.Text = "Материал:";
            lblMaterial.Font = new Font("Segoe UI", 10);
            lblMaterial.AutoSize = true;
            lblMaterial.Location = new Point(20, 330);

            txtMaterial = new PlaceholderTextBox();
            txtMaterial.Font = new Font("Segoe UI", 10);
            txtMaterial.Location = new Point(150, 327);
            txtMaterial.Size = new Size(220, 25);
            txtMaterial.PlaceholderText = "Введите материал";

            // Доступность
            chkAvailable = new CheckBox();
            chkAvailable.Text = "Доступен для заказа";
            chkAvailable.Font = new Font("Segoe UI", 10);
            chkAvailable.AutoSize = true;
            chkAvailable.Location = new Point(150, 367);

            // Кнопки
            btnSave = new Button();
            btnSave.Text = "Сохранить";
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSave.BackColor = Color.FromArgb(46, 204, 113);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Size = new Size(120, 40);
            btnSave.Location = new Point(80, 410);
            btnSave.Cursor = Cursors.Hand;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button();
            btnCancel.Text = "Отмена";
            btnCancel.Font = new Font("Segoe UI", 10);
            btnCancel.BackColor = Color.FromArgb(231, 76, 60);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Size = new Size(120, 40);
            btnCancel.Location = new Point(220, 410);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            // Добавление элементов
            Controls.Add(lblTitle);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblDescription);
            Controls.Add(txtDescription);
            Controls.Add(lblCategory);
            Controls.Add(cmbCategory);
            Controls.Add(lblPrice);
            Controls.Add(numPrice);
            Controls.Add(lblStock);
            Controls.Add(numStock);
            Controls.Add(lblDimensions);
            Controls.Add(txtDimensions);
            Controls.Add(lblMaterial);
            Controls.Add(txtMaterial);
            Controls.Add(chkAvailable);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
        }

        private void LoadFurnitureData()
        {
            if (Furniture.Id > 0)
            {
                txtName.Text = Furniture.Name;
                txtDescription.Text = Furniture.Description;

                // Устанавливаем категорию
                foreach (var item in cmbCategory.Items)
                {
                    if (item is FurnitureCategory category && category == Furniture.Category)
                    {
                        cmbCategory.SelectedItem = item;
                        break;
                    }
                }

                numPrice.Value = Furniture.Price;
                numStock.Value = Furniture.StockQuantity;
                txtDimensions.Text = Furniture.Dimensions;
                txtMaterial.Text = Furniture.Material;
                chkAvailable.Checked = Furniture.IsAvailable;
            }
            else
            {
                cmbCategory.SelectedIndex = 0;
                chkAvailable.Checked = true;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название товара", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Обновление данных
            Furniture.Name = txtName.Text;
            Furniture.Description = txtDescription.Text;
            Furniture.Category = (FurnitureCategory)cmbCategory.SelectedItem;
            Furniture.Price = numPrice.Value;
            Furniture.StockQuantity = (int)numStock.Value;
            Furniture.Dimensions = txtDimensions.Text;
            Furniture.Material = txtMaterial.Text;
            Furniture.IsAvailable = chkAvailable.Checked;

            if (Furniture.Id == 0)
            {
                // Новый товар
                Furniture.AddedDate = DateTime.Now;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}