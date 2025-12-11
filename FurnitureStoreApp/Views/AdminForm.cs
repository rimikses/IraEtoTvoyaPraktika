// FurnitureStoreApp/Views/AdminForm.cs
using FurnitureStoreApp.Models;
using FurnitureStoreApp.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace FurnitureStoreApp.Views
{
    public class AdminForm : Form
    {
        private DataService dataService;
        private List<Furniture> furnitureList;
        private DataGridView dataGridView;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnSave;
        private Button btnBack;
        private TabControl tabControl;
        private TabPage tabFurniture;
        private TabPage tabOrders;
        private TabPage tabUsers;
        private DataGridView ordersGridView;
        private DataGridView usersGridView;
        private Label lblStats;

        public AdminForm()
        {
            dataService = new DataService();
            furnitureList = dataService.GetAllFurniture();
            InitializeComponents();
            LoadFurnitureData();
            LoadOrdersData();
            LoadUsersData();
            UpdateStats();
        }

        private void InitializeComponents()
        {
            Text = "Админ-панель - Мебельный магазин";
            Size = new Size(1000, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(240, 240, 240);

            // Заголовок
            var lblTitle = new Label();
            lblTitle.Text = "АДМИНИСТРАТИВНАЯ ПАНЕЛЬ";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 15);

            // Панель управления
            var controlPanel = new Panel();
            controlPanel.Dock = DockStyle.Top;
            controlPanel.Height = 100;
            controlPanel.BackColor = Color.FromArgb(52, 73, 94);
            controlPanel.Padding = new Padding(10);

            btnAdd = CreateAdminButton("Добавить", Color.FromArgb(46, 204, 113), 20);
            btnEdit = CreateAdminButton("Редактировать", Color.FromArgb(241, 196, 15), 140);
            btnDelete = CreateAdminButton("Удалить", Color.FromArgb(231, 76, 60), 260);
            btnSave = CreateAdminButton("Сохранить", Color.FromArgb(52, 152, 219), 380);
            btnBack = CreateAdminButton("Назад", Color.FromArgb(149, 165, 166), 500);

            controlPanel.Controls.Add(lblTitle);
            controlPanel.Controls.Add(btnAdd);
            controlPanel.Controls.Add(btnEdit);
            controlPanel.Controls.Add(btnDelete);
            controlPanel.Controls.Add(btnSave);
            controlPanel.Controls.Add(btnBack);

            // Статистика
            lblStats = new Label();
            lblStats.Font = new Font("Segoe UI", 10);
            lblStats.ForeColor = Color.White;
            lblStats.AutoSize = true;
            lblStats.Location = new Point(600, 40);
            controlPanel.Controls.Add(lblStats);

            // TabControl для разделов
            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Segoe UI", 10);

            // Вкладка товаров
            tabFurniture = new TabPage("Управление товарами");
            InitializeFurnitureTab();

            // Вкладка заказов
            tabOrders = new TabPage("Заказы");
            InitializeOrdersTab();

            // Вкладка пользователей
            tabUsers = new TabPage("Пользователи");
            InitializeUsersTab();

            tabControl.TabPages.Add(tabFurniture);
            tabControl.TabPages.Add(tabOrders);
            tabControl.TabPages.Add(tabUsers);

            Controls.Add(controlPanel);
            Controls.Add(tabControl);

            // Обработчики событий
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnSave.Click += BtnSave_Click;
            btnBack.Click += (s, e) => this.Close();
        }

        private Button CreateAdminButton(string text, Color color, int left)
        {
            var button = new Button();
            button.Text = text;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button.Size = new Size(120, 40);
            button.Location = new Point(left, 40);
            button.Cursor = Cursors.Hand;
            return button;
        }

        private void InitializeFurnitureTab()
        {
            dataGridView = new DataGridView();
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.BackgroundColor = Color.White;
            dataGridView.BorderStyle = BorderStyle.None;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.MultiSelect = false;
            dataGridView.ReadOnly = true;
            dataGridView.Font = new Font("Segoe UI", 10);

            // Настраиваем колонки
            dataGridView.Columns.Add("Id", "ID");
            dataGridView.Columns.Add("Name", "Название");
            dataGridView.Columns.Add("Category", "Категория");
            dataGridView.Columns.Add("Price", "Цена");
            dataGridView.Columns.Add("Stock", "Количество");
            dataGridView.Columns.Add("Description", "Описание");
            dataGridView.Columns.Add("Available", "Доступен");

            dataGridView.Columns["Id"].Width = 50;
            dataGridView.Columns["Price"].DefaultCellStyle.Format = "C";

            tabFurniture.Controls.Add(dataGridView);
        }

        private void InitializeOrdersTab()
        {
            ordersGridView = new DataGridView();
            ordersGridView.Dock = DockStyle.Fill;
            ordersGridView.BackgroundColor = Color.White;
            ordersGridView.BorderStyle = BorderStyle.None;
            ordersGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ordersGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ordersGridView.ReadOnly = true;
            ordersGridView.Font = new Font("Segoe UI", 10);

            ordersGridView.Columns.Add("Id", "ID заказа");
            ordersGridView.Columns.Add("UserId", "ID пользователя");
            ordersGridView.Columns.Add("OrderDate", "Дата заказа");
            ordersGridView.Columns.Add("TotalAmount", "Сумма");
            ordersGridView.Columns.Add("Status", "Статус");

            ordersGridView.Columns["TotalAmount"].DefaultCellStyle.Format = "C";
            ordersGridView.Columns["OrderDate"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";

            tabOrders.Controls.Add(ordersGridView);
        }

        private void InitializeUsersTab()
        {
            usersGridView = new DataGridView();
            usersGridView.Dock = DockStyle.Fill;
            usersGridView.BackgroundColor = Color.White;
            usersGridView.BorderStyle = BorderStyle.None;
            usersGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            usersGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            usersGridView.ReadOnly = true;
            usersGridView.Font = new Font("Segoe UI", 10);

            usersGridView.Columns.Add("Id", "ID");
            usersGridView.Columns.Add("Username", "Имя пользователя");
            usersGridView.Columns.Add("Email", "Email");
            usersGridView.Columns.Add("Role", "Роль");
            usersGridView.Columns.Add("RegDate", "Дата регистрации");

            usersGridView.Columns["RegDate"].DefaultCellStyle.Format = "dd.MM.yyyy";

            tabUsers.Controls.Add(usersGridView);
        }

        private void LoadFurnitureData()
        {
            dataGridView.Rows.Clear();
            foreach (var furniture in furnitureList)
            {
                dataGridView.Rows.Add(
                    furniture.Id,
                    furniture.Name,
                    furniture.Category.ToString(),
                    furniture.Price,
                    furniture.StockQuantity,
                    furniture.Description,
                    furniture.IsAvailable ? "Да" : "Нет"
                );
            }
        }

        private void LoadOrdersData()
        {
            var ordersFilePath = @"Data\orders.json";
            if (File.Exists(ordersFilePath))
            {
                var json = File.ReadAllText(ordersFilePath);
                var orders = JsonConvert.DeserializeObject<List<Order>>(json) ?? new List<Order>();

                ordersGridView.Rows.Clear();
                foreach (var order in orders)
                {
                    ordersGridView.Rows.Add(
                        order.Id,
                        order.UserId,
                        order.OrderDate,
                        order.TotalAmount,
                        order.Status.ToString()
                    );
                }
            }
        }

        private void LoadUsersData()
        {
            var usersFilePath = @"Data\users.json";
            if (File.Exists(usersFilePath))
            {
                var json = File.ReadAllText(usersFilePath);
                var users = JsonConvert.DeserializeObject<List<User>>(json) ?? new List<User>();

                usersGridView.Rows.Clear();
                foreach (var user in users)
                {
                    usersGridView.Rows.Add(
                        user.Id,
                        user.Username,
                        user.Email,
                        user.Role.ToString(),
                        user.RegistrationDate
                    );
                }
            }
        }

        private void UpdateStats()
        {
            var userCount = usersGridView.RowCount;
            var orderCount = ordersGridView.RowCount;
            var furnitureCount = furnitureList.Count;
            var totalRevenue = dataService.GetTotalInventoryValue();

            lblStats.Text = $"Товары: {furnitureCount} | Заказы: {orderCount} | " +
                           $"Пользователи: {userCount} | Общая стоимость: {totalRevenue:C}";
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var editForm = new FurnitureEditForm(null);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                dataService.AddFurniture(editForm.Furniture);
                furnitureList = dataService.GetAllFurniture();
                LoadFurnitureData();
                UpdateStats();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                var row = dataGridView.SelectedRows[0];
                var id = (int)row.Cells["Id"].Value;
                var furniture = furnitureList.FirstOrDefault(f => f.Id == id);

                if (furniture != null)
                {
                    var editForm = new FurnitureEditForm(furniture);
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        dataService.UpdateFurniture(editForm.Furniture);
                        furnitureList = dataService.GetAllFurniture();
                        LoadFurnitureData();
                        UpdateStats();
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для редактирования", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                var result = MessageBox.Show("Удалить выбранный товар?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    var row = dataGridView.SelectedRows[0];
                    var id = (int)row.Cells["Id"].Value;

                    dataService.DeleteFurniture(id);
                    furnitureList = dataService.GetAllFurniture();
                    LoadFurnitureData();
                    UpdateStats();
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для удаления", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                dataService.SaveFurniture();
                MessageBox.Show("Данные успешно сохранены", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}