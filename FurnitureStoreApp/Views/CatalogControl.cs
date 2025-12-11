// FurnitureStoreApp/Views/CatalogControl.cs
using FurnitureStoreApp.Helpers;
using FurnitureStoreApp.Models;
using FurnitureStoreApp.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace FurnitureStoreApp.Views
{
    public class CatalogControl : UserControl
    {
        private DataService _dataService;
        private List<Furniture> _currentFurniture;
        private FlowLayoutPanel furniturePanel;
        private ComboBox cmbCategory;
        private ComboBox cmbSort;
        private PlaceholderTextBox txtSearch;
        private Button btnSearch;
        private Button btnReset;
        private Label lblResultsCount;

        public CatalogControl(DataService dataService)
        {
            _dataService = dataService;
            _currentFurniture = _dataService.GetAllFurniture();
            InitializeComponents();
            LoadFurniture();
        }

        private void InitializeComponents()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.White;
            AutoScroll = true;

            // Главная панель
            var mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BackColor = Color.White;

            // Панель фильтров
            var filterPanel = new Panel();
            filterPanel.Dock = DockStyle.Top;
            filterPanel.Height = 90;
            filterPanel.BackColor = Color.FromArgb(245, 245, 245);
            filterPanel.BorderStyle = BorderStyle.FixedSingle;

            // Панель поиска
            var searchPanel = new Panel();
            searchPanel.Location = new Point(20, 10);
            searchPanel.Size = new Size(400, 30);

            txtSearch = new PlaceholderTextBox();
            txtSearch.Location = new Point(0, 0);
            txtSearch.Size = new Size(250, 30);
            txtSearch.PlaceholderText = "Поиск мебели...";
            txtSearch.Font = new Font("Segoe UI", 10);

            btnSearch = new Button();
            btnSearch.Text = "Найти";
            btnSearch.Location = new Point(260, 0);
            btnSearch.Size = new Size(60, 30);
            btnSearch.BackColor = Color.FromArgb(52, 152, 219);
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.Font = new Font("Segoe UI", 9);

            btnReset = new Button();
            btnReset.Text = "Сброс";
            btnReset.Location = new Point(330, 0);
            btnReset.Size = new Size(60, 30);
            btnReset.BackColor = Color.FromArgb(231, 76, 60);
            btnReset.ForeColor = Color.White;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.Cursor = Cursors.Hand;
            btnReset.Font = new Font("Segoe UI", 9);

            searchPanel.Controls.Add(txtSearch);
            searchPanel.Controls.Add(btnSearch);
            searchPanel.Controls.Add(btnReset);

            // Панель фильтров и сортировки
            var filterSortPanel = new Panel();
            filterSortPanel.Location = new Point(20, 50);
            filterSortPanel.Size = new Size(800, 30);

            var lblCategory = new Label();
            lblCategory.Text = "Категория:";
            lblCategory.Location = new Point(0, 5);
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 10);

            cmbCategory = new ComboBox();
            cmbCategory.Location = new Point(80, 0);
            cmbCategory.Size = new Size(150, 30);
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Segoe UI", 10);

            // Заполнение категорий
            cmbCategory.Items.Add("Все категории");
            foreach (FurnitureCategory category in Enum.GetValues(typeof(FurnitureCategory)))
            {
                cmbCategory.Items.Add(category);
            }
            cmbCategory.SelectedIndex = 0;

            var lblSort = new Label();
            lblSort.Text = "Сортировка:";
            lblSort.Location = new Point(250, 5);
            lblSort.AutoSize = true;
            lblSort.Font = new Font("Segoe UI", 10);

            cmbSort = new ComboBox();
            cmbSort.Location = new Point(330, 0);
            cmbSort.Size = new Size(180, 30);
            cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSort.Font = new Font("Segoe UI", 10);

            cmbSort.Items.Add("По умолчанию");
            cmbSort.Items.Add("По цене (возрастание)");
            cmbSort.Items.Add("По цене (убывание)");
            cmbSort.Items.Add("По названию");
            cmbSort.SelectedIndex = 0;

            // Счетчик результатов
            lblResultsCount = new Label();
            lblResultsCount.Text = $"Найдено товаров: {_currentFurniture.Count}";
            lblResultsCount.Location = new Point(550, 5);
            lblResultsCount.AutoSize = true;
            lblResultsCount.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblResultsCount.ForeColor = Color.FromArgb(52, 152, 219);

            filterSortPanel.Controls.Add(lblCategory);
            filterSortPanel.Controls.Add(cmbCategory);
            filterSortPanel.Controls.Add(lblSort);
            filterSortPanel.Controls.Add(cmbSort);
            filterSortPanel.Controls.Add(lblResultsCount);

            filterPanel.Controls.Add(searchPanel);
            filterPanel.Controls.Add(filterSortPanel);

            // Панель для отображения мебели с прокруткой
            furniturePanel = new FlowLayoutPanel();
            furniturePanel.Dock = DockStyle.Fill;
            furniturePanel.AutoScroll = true;
            furniturePanel.Padding = new Padding(20);
            furniturePanel.BackColor = Color.White;
            furniturePanel.WrapContents = true;

            // Добавление элементов
            mainPanel.Controls.Add(filterPanel);
            mainPanel.Controls.Add(furniturePanel);
            Controls.Add(mainPanel);

            // Обработчики событий
            btnSearch.Click += BtnSearch_Click;
            cmbCategory.SelectedIndexChanged += FilterChanged;
            cmbSort.SelectedIndexChanged += FilterChanged;
            btnReset.Click += BtnReset_Click;
        }

        private void LoadFurniture()
        {
            furniturePanel.SuspendLayout();
            furniturePanel.Controls.Clear();

            if (_currentFurniture.Count == 0)
            {
                // Показываем сообщение, если товаров нет
                var noItemsLabel = new Label();
                noItemsLabel.Text = "Товары не найдены\nПопробуйте изменить параметры поиска";
                noItemsLabel.TextAlign = ContentAlignment.MiddleCenter;
                noItemsLabel.Dock = DockStyle.Fill;
                noItemsLabel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                noItemsLabel.ForeColor = Color.Gray;
                furniturePanel.Controls.Add(noItemsLabel);
            }
            else
            {
                foreach (var furniture in _currentFurniture)
                {
                    var itemControl = CreateFurnitureItem(furniture);
                    furniturePanel.Controls.Add(itemControl);
                }
            }

            furniturePanel.ResumeLayout();
            lblResultsCount.Text = $"Найдено товаров: {_currentFurniture.Count}";
        }

        private Control CreateFurnitureItem(Furniture furniture)
        {
            // Используем кастомную панель или обычную с обработкой Paint
            var panel = new FurnitureItemPanel();
            panel.Size = new Size(250, 350);
            panel.BackColor = Color.White;
            panel.Margin = new Padding(10);
            panel.Cursor = Cursors.Hand;
            panel.FurnitureData = furniture;

            // Изображение товара
            var pictureBox = new PictureBox();
            pictureBox.Size = new Size(230, 180);
            pictureBox.Location = new Point(10, 10);
            pictureBox.BackColor = Color.FromArgb(245, 245, 245);
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.BorderStyle = BorderStyle.FixedSingle;

            pictureBox.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Рисуем мебель в зависимости от категории
                using (var brush = new SolidBrush(GetCategoryColor(furniture.Category)))
                {
                    switch (furniture.Category)
                    {
                        case FurnitureCategory.Chairs:
                            g.FillRectangle(brush, 30, 100, 170, 80); // Сиденье
                            g.FillRectangle(brush, 80, 40, 70, 70);   // Спинка
                            break;
                        case FurnitureCategory.Tables:
                            g.FillRectangle(brush, 50, 120, 150, 20); // Столешница
                            g.FillRectangle(brush, 100, 140, 50, 40); // Ножка
                            break;
                        case FurnitureCategory.Sofas:
                            g.FillRectangle(brush, 30, 100, 190, 80); // Основа
                            g.FillRectangle(brush, 40, 60, 170, 50);  // Спинка
                            break;
                        default:
                            g.FillRectangle(brush, 30, 40, 170, 120);
                            break;
                    }
                }

                // Название мебели
                using (var font = new Font("Arial", 16, FontStyle.Bold))
                {
                    var size = g.MeasureString(furniture.Name[0].ToString(), font);
                    g.DrawString(furniture.Name[0].ToString(), font, Brushes.White,
                        115 - size.Width / 2, 100 - size.Height / 2);
                }
            };

            // Название
            var lblName = new Label();
            lblName.Text = furniture.Name;
            lblName.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblName.Location = new Point(10, 200);
            lblName.Size = new Size(230, 25);
            lblName.TextAlign = ContentAlignment.MiddleLeft;

            // Описание
            var lblDescription = new Label();
            lblDescription.Text = furniture.Description.Length > 50
                ? furniture.Description.Substring(0, 50) + "..."
                : furniture.Description;
            lblDescription.Font = new Font("Segoe UI", 9);
            lblDescription.Location = new Point(10, 230);
            lblDescription.Size = new Size(230, 40);
            lblDescription.ForeColor = Color.Gray;

            // Цена
            var lblPrice = new Label();
            lblPrice.Text = string.Format("Цена: {0:C}", furniture.Price);
            lblPrice.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblPrice.Location = new Point(10, 280);
            lblPrice.Size = new Size(230, 25);
            lblPrice.ForeColor = Color.FromArgb(46, 204, 113);

            // Категория
            var lblCategory = new Label();
            lblCategory.Text = string.Format("Категория: {0}", furniture.Category);
            lblCategory.Font = new Font("Segoe UI", 9);
            lblCategory.Location = new Point(10, 305);
            lblCategory.Size = new Size(230, 20);
            lblCategory.ForeColor = Color.FromArgb(127, 140, 141);

            // Кнопка добавления в корзину
            var btnAdd = new Button();
            btnAdd.Text = "В корзину";
            btnAdd.Location = new Point(150, 330);
            btnAdd.Size = new Size(90, 30);
            btnAdd.BackColor = Color.FromArgb(52, 152, 219);
            btnAdd.ForeColor = Color.White;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Font = new Font("Segoe UI", 9);
            btnAdd.Click += (s, e) =>
            {
                MessageBox.Show($"Товар '{furniture.Name}' добавлен в корзину!",
                    "Корзина", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            panel.Controls.Add(pictureBox);
            panel.Controls.Add(lblName);
            panel.Controls.Add(lblDescription);
            panel.Controls.Add(lblPrice);
            panel.Controls.Add(lblCategory);
            panel.Controls.Add(btnAdd);

            return panel;
        }

        private Color GetCategoryColor(FurnitureCategory category)
        {
            switch (category)
            {
                case FurnitureCategory.Chairs: return Color.FromArgb(52, 152, 219);
                case FurnitureCategory.Tables: return Color.FromArgb(155, 89, 182);
                case FurnitureCategory.Sofas: return Color.FromArgb(230, 126, 34);
                case FurnitureCategory.Beds: return Color.FromArgb(46, 204, 113);
                case FurnitureCategory.Wardrobes: return Color.FromArgb(241, 196, 15);
                case FurnitureCategory.Cabinets: return Color.FromArgb(231, 76, 60);
                default: return Color.FromArgb(52, 152, 219);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var filtered = _dataService.GetAllFurniture();

            // Поиск
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                filtered = _dataService.SearchFurniture(txtSearch.Text);
            }

            // Фильтрация по категории
            if (cmbCategory.SelectedIndex > 0)
            {
                var category = (FurnitureCategory)cmbCategory.SelectedItem;
                filtered = filtered.Where(f => f.Category == category).ToList();
            }

            // Сортировка
            switch (cmbSort.SelectedIndex)
            {
                case 1:
                    filtered = filtered.OrderBy(f => f.Price).ToList();
                    break;
                case 2:
                    filtered = filtered.OrderByDescending(f => f.Price).ToList();
                    break;
                case 3:
                    filtered = filtered.OrderBy(f => f.Name).ToList();
                    break;
            }

            _currentFurniture = filtered;
            LoadFurniture();
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            cmbCategory.SelectedIndex = 0;
            cmbSort.SelectedIndex = 0;
            _currentFurniture = _dataService.GetAllFurniture();
            LoadFurniture();
        }

        // Вложенный класс для панели товара
        private class FurnitureItemPanel : Panel
        {
            private Color borderColor = Color.Silver;
            private Color hoverBorderColor = Color.FromArgb(52, 152, 219);
            private bool isHovered = false;

            public Furniture FurnitureData { get; set; }

            public FurnitureItemPanel()
            {
                this.DoubleBuffered = true;
                this.BorderStyle = BorderStyle.FixedSingle;

                this.MouseEnter += (s, e) =>
                {
                    isHovered = true;
                    this.Invalidate();
                };

                this.MouseLeave += (s, e) =>
                {
                    isHovered = false;
                    this.Invalidate();
                };
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                // Рисуем границу с учетом состояния hover
                using (var pen = new Pen(isHovered ? hoverBorderColor : borderColor, 1))
                {
                    var rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
                    e.Graphics.DrawRectangle(pen, rect);
                }
            }
        }
    }
}