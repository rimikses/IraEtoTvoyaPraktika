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
    public class MainForm : Form
    {
        private DataService _dataService;
        private CartService cartService;

        // Основные элементы интерфейса
        private Panel mainPanel;
        private Panel leftPanel;
        private Panel rightPanel;
        private Panel contentPanel;

        // Элементы боковой панели
        private PictureBox logoPictureBox;
        private Button btnToggleSidebar;
        private Label lblStoreName;
        private Label lblUserInfo;
        private Timer sidebarAnimationTimer;

        // Кнопки навигации
        private Button btnCatalog;
        private Button btnCart;
        private Button btnProfile;
        private Button btnOrders;
        private Button btnMap;
        private Button btnAdmin;
        private Button btnLogout;

        // Часы и дата
        private Label lblClock;
        private Label lblDate;
        private Timer clockTimer;

        // Статус боковой панели
        private bool isSidebarCollapsed = false;
        private int sidebarExpandedWidth = 300;
        private int sidebarCollapsedWidth = 60;
        private int animationStep = 15;

        // Статистика корзины
        private Label lblCartStats;
        private Timer cartUpdateTimer;

        public MainForm()
        {
            _dataService = new DataService();

            // Инициализация корзины для текущего пользователя
            var currentUser = AuthService.Instance.CurrentUser;
            if (currentUser != null)
            {
                cartService = new CartService(currentUser.Id);
            }

            InitializeComponents();
            SetupClock();
            SetupSidebarAnimation();
            SetupCartTimer();
            ShowCatalog(); // Показываем каталог по умолчанию
        }

        private void InitializeComponents()
        {
            // Получаем текущего пользователя
            var currentUser = AuthService.Instance.CurrentUser;

            // Настройка формы
            Text = "Мебельный магазин - Главная";
            Size = new Size(1300, 800);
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
            rightPanel.BackColor = Color.FromArgb(240, 240, 240);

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
            logoPictureBox = new PictureBox();
            logoPictureBox.Size = new Size(120, 120);
            logoPictureBox.Location = new Point((sidebarExpandedWidth - 120) / 2, 20);
            logoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            logoPictureBox.Image = CreateLogo();

            // Название магазина
            lblStoreName = new Label();
            lblStoreName.Text = "МЕБЕЛЬНЫЙ РАЙ";
            lblStoreName.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblStoreName.ForeColor = Color.White;
            lblStoreName.TextAlign = ContentAlignment.MiddleCenter;
            lblStoreName.AutoSize = false;
            lblStoreName.Size = new Size(sidebarExpandedWidth - 20, 50);
            lblStoreName.Location = new Point(10, 150);

            // Информация о пользователе
            lblUserInfo = new Label();
            lblUserInfo.Text = $"👤 {currentUser.Username}\n" +
                              $"📧 {currentUser.Email}\n" +
                              $"🎯 {currentUser.Role}";
            lblUserInfo.Font = new Font("Segoe UI", 11);
            lblUserInfo.ForeColor = Color.FromArgb(189, 195, 199);
            lblUserInfo.TextAlign = ContentAlignment.MiddleLeft;
            lblUserInfo.AutoSize = false;
            lblUserInfo.Size = new Size(sidebarExpandedWidth - 20, 80);
            lblUserInfo.Location = new Point(10, 210);

            // Создаем кнопки навигации
            int buttonTop = 300;
            int buttonSpacing = 55;

            btnCatalog = CreateNavButton("📦 Каталог", buttonTop);
            buttonTop += buttonSpacing;

            btnCart = CreateNavButton("🛒 Корзина", buttonTop);
            buttonTop += buttonSpacing;

            btnOrders = CreateNavButton("📋 Мои заказы", buttonTop);
            buttonTop += buttonSpacing;

            btnProfile = CreateNavButton("👤 Профиль", buttonTop);
            buttonTop += buttonSpacing;

            btnMap = CreateNavButton("📍 Карта", buttonTop);
            buttonTop += buttonSpacing;

            // Добавляем кнопку админ-панели только для администраторов
            if (AuthService.Instance.IsAdmin())
            {
                btnAdmin = CreateNavButton("⚙️ Админ", buttonTop);
                btnAdmin.Click += (s, e) => ShowAdminPanel();
                leftPanel.Controls.Add(btnAdmin);
                buttonTop += buttonSpacing;
            }

            btnLogout = CreateNavButton("🚪 Выход", buttonTop);

            // Статистика корзины
            var cartStatsPanel = new Panel();
            cartStatsPanel.Size = new Size(sidebarExpandedWidth - 20, 60);
            cartStatsPanel.Location = new Point(10, buttonTop + 30);
            cartStatsPanel.BackColor = Color.FromArgb(44, 62, 80);
            cartStatsPanel.BorderStyle = BorderStyle.FixedSingle;

            lblCartStats = new Label();
            lblCartStats.Text = $"🛒 Корзина:\nТоваров: 0 | Сумма: 0 ₽";
            lblCartStats.Font = new Font("Segoe UI", 10);
            lblCartStats.ForeColor = Color.White;
            lblCartStats.TextAlign = ContentAlignment.MiddleCenter;
            lblCartStats.AutoSize = false;
            lblCartStats.Size = new Size(sidebarExpandedWidth - 40, 50);
            lblCartStats.Location = new Point(5, 5);

            cartStatsPanel.Controls.Add(lblCartStats);

            // Часы и дата на боковой панели
            var timePanel = new Panel();
            timePanel.Size = new Size(sidebarExpandedWidth - 20, 50);
            timePanel.Location = new Point(10, buttonTop + 100);
            timePanel.BackColor = Color.FromArgb(44, 62, 80);

            lblDate = new Label();
            lblDate.Font = new Font("Segoe UI", 9);
            lblDate.ForeColor = Color.FromArgb(189, 195, 199);
            lblDate.TextAlign = ContentAlignment.MiddleCenter;
            lblDate.AutoSize = false;
            lblDate.Size = new Size(sidebarExpandedWidth - 20, 20); // ИСПРАВЛЕНО: было Width
            lblDate.Location = new Point(0, 5);

            lblClock = new Label();
            lblClock.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblClock.ForeColor = Color.FromArgb(52, 152, 219);
            lblClock.TextAlign = ContentAlignment.MiddleCenter;
            lblClock.AutoSize = false;
            lblClock.Size = new Size(sidebarExpandedWidth - 20, 25);
            lblClock.Location = new Point(0, 25);

            timePanel.Controls.Add(lblDate);
            timePanel.Controls.Add(lblClock);

            // Добавление элементов на левую панель
            leftPanel.Controls.Add(btnToggleSidebar);
            leftPanel.Controls.Add(logoPictureBox);
            leftPanel.Controls.Add(lblStoreName);
            leftPanel.Controls.Add(lblUserInfo);
            leftPanel.Controls.Add(btnCatalog);
            leftPanel.Controls.Add(btnCart);
            leftPanel.Controls.Add(btnOrders);
            leftPanel.Controls.Add(btnProfile);
            leftPanel.Controls.Add(btnMap);
            leftPanel.Controls.Add(btnLogout);
            leftPanel.Controls.Add(cartStatsPanel);
            leftPanel.Controls.Add(timePanel);

            // --- ПРАВАЯ ПАНЕЛЬ ---

            // Верхняя панель с заголовком
            var topPanel = new Panel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 80;
            topPanel.BackColor = Color.White;
            topPanel.BorderStyle = BorderStyle.None;
            topPanel.Padding = new Padding(20, 0, 20, 0);

            var lblPageTitle = new Label();
            lblPageTitle.Text = "КАТАЛОГ МЕБЕЛИ";
            lblPageTitle.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblPageTitle.AutoSize = true;
            lblPageTitle.Location = new Point(0, 20);
            lblPageTitle.Tag = "pageTitle";

            // Кнопка обновления
            var btnRefresh = new Button();
            btnRefresh.Text = "🔄";
            btnRefresh.Font = new Font("Segoe UI", 16);
            btnRefresh.BackColor = Color.FromArgb(52, 152, 219);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Size = new Size(50, 50);
            btnRefresh.Location = new Point(topPanel.Width - 180, 15);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Click += (s, e) => RefreshCurrentPage();

            // Кнопка поиска
            var btnSearch = new Button();
            btnSearch.Text = "🔍";
            btnSearch.Font = new Font("Segoe UI", 16);
            btnSearch.BackColor = Color.FromArgb(46, 204, 113);
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Size = new Size(50, 50);
            btnSearch.Location = new Point(topPanel.Width - 120, 15);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.Click += (s, e) => ShowSearchDialog();

            // Кнопка помощи
            var btnHelp = new Button();
            btnHelp.Text = "❓";
            btnHelp.Font = new Font("Segoe UI", 16);
            btnHelp.BackColor = Color.FromArgb(241, 196, 15);
            btnHelp.ForeColor = Color.White;
            btnHelp.FlatStyle = FlatStyle.Flat;
            btnHelp.FlatAppearance.BorderSize = 0;
            btnHelp.Size = new Size(50, 50);
            btnHelp.Location = new Point(topPanel.Width - 60, 15);
            btnHelp.Cursor = Cursors.Hand;
            btnHelp.Click += (s, e) => ShowHelp();

            topPanel.Controls.Add(lblPageTitle);
            topPanel.Controls.Add(btnRefresh);
            topPanel.Controls.Add(btnSearch);
            topPanel.Controls.Add(btnHelp);

            // Контейнер для контента
            contentPanel = new Panel();
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.BackColor = Color.FromArgb(240, 240, 240);
            contentPanel.AutoScroll = true;

            rightPanel.Controls.Add(topPanel);
            rightPanel.Controls.Add(contentPanel);

            // Добавление панелей на главную панель
            mainPanel.Controls.Add(leftPanel);
            mainPanel.Controls.Add(rightPanel);

            // Добавление главной панели на форму
            Controls.Add(mainPanel);

            // Обработчики событий кнопок навигации
            btnCatalog.Click += (s, e) => ShowCatalog();
            btnCart.Click += (s, e) => ShowCart();
            btnOrders.Click += (s, e) => ShowOrders();
            btnProfile.Click += (s, e) => ShowProfile();
            btnMap.Click += (s, e) => ShowMap();
            btnLogout.Click += BtnLogout_Click;

            // Обработчик изменения размера формы
            this.Resize += MainForm_Resize;

            // Обновляем статистику корзины при загрузке
            UpdateCartStats();
        }

        private Button CreateNavButton(string text, int top)
        {
            var button = new Button();
            button.Text = text;
            button.Tag = text;
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = Color.Transparent;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 12);
            button.Height = 50;
            button.Width = sidebarExpandedWidth - 20;
            button.Location = new Point(10, top);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(15, 0, 0, 0);
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 128, 185);
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 128, 185, 100);

            return button;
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

            foreach (Control control in leftPanel.Controls)
            {
                if (control == btnToggleSidebar) continue;

                if (showContent)
                {
                    // Показываем содержимое
                    control.Visible = true;

                    if (control is Label label)
                    {
                        label.TextAlign = ContentAlignment.MiddleLeft;
                    }
                    else if (control is Button btn)
                    {
                        // Восстанавливаем полный текст кнопок
                        string fullText = GetButtonFullText(btn);
                        if (btn.Text != fullText)
                        {
                            btn.Text = fullText;
                            btn.TextAlign = ContentAlignment.MiddleLeft;
                            btn.Padding = new Padding(15, 0, 0, 0);
                        }
                    }

                    // Восстанавливаем размеры и позиции
                    if (control == logoPictureBox)
                    {
                        control.Size = new Size(120, 120);
                        control.Location = new Point((leftPanel.Width - 120) / 2, 20);
                    }
                }
                else
                {
                    // Скрываем или минимизируем содержимое
                    if (control == logoPictureBox)
                    {
                        control.Visible = true;
                        control.Size = new Size(40, 40);
                        control.Location = new Point(10, 20);
                    }
                    else if (control is Button btn && btn != btnToggleSidebar)
                    {
                        // Оставляем только иконку для кнопок
                        if (btn.Text.Length > 0)
                        {
                            // Берем первый символ (эмодзи)
                            string icon = btn.Text.Substring(0, 2); // Берем эмодзи (2 символа)
                            btn.Text = icon;
                            btn.TextAlign = ContentAlignment.MiddleCenter;
                            btn.Padding = new Padding(0);
                        }
                        btn.Visible = true;
                    }
                    else if (control == lblCartStats || control == lblUserInfo ||
                             control == lblStoreName || control.Tag?.ToString() == "timePanel")
                    {
                        control.Visible = false;
                    }
                }
            }

            // Обновляем позицию кнопки сворачивания
            btnToggleSidebar.Location = new Point(leftPanel.Width - 50, 10);
            btnToggleSidebar.Text = isSidebarCollapsed ? "▶" : "◀";
        }

        private string GetButtonFullText(Button button)
        {
            if (button == btnCatalog) return "📦 Каталог";
            if (button == btnCart) return "🛒 Корзина";
            if (button == btnOrders) return "📋 Мои заказы";
            if (button == btnProfile) return "👤 Профиль";
            if (button == btnMap) return "📍 Карта";
            if (button == btnAdmin) return "⚙️ Админ";
            if (button == btnLogout) return "🚪 Выход";
            return button.Text;
        }

        private void SetupClock()
        {
            clockTimer = new Timer();
            clockTimer.Interval = 1000;
            clockTimer.Tick += (s, e) =>
            {
                lblClock.Text = DateTime.Now.ToString("HH:mm");
                lblDate.Text = DateTime.Now.ToString("dd.MM.yyyy");
            };
            clockTimer.Start();
        }

        private void SetupCartTimer()
        {
            cartUpdateTimer = new Timer();
            cartUpdateTimer.Interval = 5000; // Обновляем каждые 5 секунд
            cartUpdateTimer.Tick += (s, e) => UpdateCartStats();
            cartUpdateTimer.Start();
        }

        private void UpdateCartStats()
        {
            if (cartService != null)
            {
                int itemCount = cartService.GetTotalItems();
                decimal totalAmount = cartService.GetTotalAmount();

                lblCartStats.Text = $"🛒 Корзина:\nТоваров: {itemCount} | Сумма: {totalAmount:C}";
            }
        }

        private Image CreateLogo()
        {
            var bmp = new Bitmap(120, 120);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // Круг с градиентом
                var gradientBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new Rectangle(0, 0, 120, 120),
                    Color.FromArgb(41, 128, 185),
                    Color.FromArgb(52, 152, 219),
                    System.Drawing.Drawing2D.LinearGradientMode.Vertical);

                g.FillEllipse(gradientBrush, 0, 0, 120, 120);

                // Иконка мебели (кресло)
                using (var brush = new SolidBrush(Color.White))
                {
                    // Основа кресла
                    g.FillRectangle(brush, 30, 60, 60, 30);
                    // Спинка
                    g.FillRectangle(brush, 40, 30, 40, 35);
                    // Ножки
                    g.FillRectangle(brush, 35, 90, 10, 10);
                    g.FillRectangle(brush, 75, 90, 10, 10);
                }
            }
            return bmp;
        }

        private void BtnToggleSidebar_Click(object sender, EventArgs e)
        {
            isSidebarCollapsed = !isSidebarCollapsed;
            sidebarAnimationTimer.Start();
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            // Центрируем элементы при изменении размера
            if (logoPictureBox != null && leftPanel != null)
            {
                if (!isSidebarCollapsed)
                {
                    logoPictureBox.Location = new Point((leftPanel.Width - 120) / 2, 20);
                }
                else
                {
                    logoPictureBox.Location = new Point(10, 20);
                }
            }
        }

        // --- МЕТОДЫ ДЛЯ ОТОБРАЖЕНИЯ РАЗНЫХ СТРАНИЦ ---

        private void ShowCatalog()
        {
            ClearContentPanel();
            UpdatePageTitle("КАТАЛОГ МЕБЕЛИ");

            var catalogControl = new CatalogControl(_dataService);
            catalogControl.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(catalogControl);

            SelectNavButton(btnCatalog);
        }

        private void ShowCart()
        {
            ClearContentPanel();
            UpdatePageTitle("КОРЗИНА ПОКУПОК");

            // Создаем панель корзины
            var cartPanel = new Panel();
            cartPanel.Dock = DockStyle.Fill;
            cartPanel.BackColor = Color.White;
            cartPanel.AutoScroll = true;

            // Заголовок
            var titleLabel = new Label();
            titleLabel.Text = "Ваша корзина";
            titleLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(44, 62, 80);
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(20, 20);

            cartPanel.Controls.Add(titleLabel);

            var cartItems = cartService?.GetCartItems() ?? new List<CartItem>();

            if (cartItems.Count == 0)
            {
                // Сообщение о пустой корзине
                var emptyPanel = new Panel();
                emptyPanel.Size = new Size(600, 300);
                emptyPanel.Location = new Point(200, 150);
                emptyPanel.BackColor = Color.White;

                var emptyLabel = new Label();
                emptyLabel.Text = "🛒\nКорзина пуста\n\nДобавьте товары из каталога!";
                emptyLabel.Font = new Font("Segoe UI", 18, FontStyle.Bold);
                emptyLabel.ForeColor = Color.Gray;
                emptyLabel.TextAlign = ContentAlignment.MiddleCenter;
                emptyLabel.Dock = DockStyle.Fill;

                var btnToCatalog = new Button();
                btnToCatalog.Text = "Перейти в каталог";
                btnToCatalog.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                btnToCatalog.BackColor = Color.FromArgb(52, 152, 219);
                btnToCatalog.ForeColor = Color.White;
                btnToCatalog.FlatStyle = FlatStyle.Flat;
                btnToCatalog.FlatAppearance.BorderSize = 0;
                btnToCatalog.Size = new Size(200, 50);
                btnToCatalog.Location = new Point(200, 200);
                btnToCatalog.Cursor = Cursors.Hand;
                btnToCatalog.Click += (s, e) => ShowCatalog();

                emptyPanel.Controls.Add(emptyLabel);
                emptyPanel.Controls.Add(btnToCatalog);
                cartPanel.Controls.Add(emptyPanel);
            }
            else
            {
                // Отображение товаров в корзине
                int y = 80;
                decimal totalAmount = 0;

                foreach (var item in cartItems)
                {
                    var itemPanel = CreateCartItemPanel(item);
                    itemPanel.Location = new Point(20, y);
                    cartPanel.Controls.Add(itemPanel);

                    y += 130;
                    totalAmount += item.Price * item.Quantity;
                }

                // Панель итого
                var totalPanel = new Panel();
                totalPanel.Size = new Size(800, 80);
                totalPanel.Location = new Point(20, y + 20);
                totalPanel.BackColor = Color.FromArgb(245, 245, 245);
                totalPanel.BorderStyle = BorderStyle.FixedSingle;

                var lblTotal = new Label();
                lblTotal.Text = $"ИТОГО К ОПЛАТЕ: {totalAmount:C}";
                lblTotal.Font = new Font("Segoe UI", 18, FontStyle.Bold);
                lblTotal.ForeColor = Color.FromArgb(46, 204, 113);
                lblTotal.AutoSize = true;
                lblTotal.Location = new Point(20, 25);

                var btnCheckout = new Button();
                btnCheckout.Text = "Оформить заказ";
                btnCheckout.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                btnCheckout.BackColor = Color.FromArgb(46, 204, 113);
                btnCheckout.ForeColor = Color.White;
                btnCheckout.FlatStyle = FlatStyle.Flat;
                btnCheckout.FlatAppearance.BorderSize = 0;
                btnCheckout.Size = new Size(200, 50);
                btnCheckout.Location = new Point(580, 15);
                btnCheckout.Cursor = Cursors.Hand;
                btnCheckout.Click += (s, e) => ShowCheckoutForm();

                totalPanel.Controls.Add(lblTotal);
                totalPanel.Controls.Add(btnCheckout);
                cartPanel.Controls.Add(totalPanel);
            }

            contentPanel.Controls.Add(cartPanel);
            SelectNavButton(btnCart);
        }

        private Panel CreateCartItemPanel(CartItem item)
        {
            var panel = new Panel();
            panel.Size = new Size(800, 120);
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.FixedSingle;

            // Название товара
            var lblName = new Label();
            lblName.Text = item.FurnitureName;
            lblName.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblName.Location = new Point(20, 20);
            lblName.Size = new Size(400, 30);

            // Цена
            var lblPrice = new Label();
            lblPrice.Text = $"Цена: {item.Price:C}";
            lblPrice.Font = new Font("Segoe UI", 12);
            lblPrice.Location = new Point(20, 60);
            lblPrice.ForeColor = Color.Gray;

            // Общая стоимость
            var lblTotal = new Label();
            lblTotal.Text = $"Сумма: {item.Price * item.Quantity:C}";
            lblTotal.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTotal.Location = new Point(20, 85);
            lblTotal.ForeColor = Color.FromArgb(46, 204, 113);

            // Управление количеством
            var quantityPanel = new Panel();
            quantityPanel.Location = new Point(500, 40);
            quantityPanel.Size = new Size(150, 40);

            var btnDecrease = new Button();
            btnDecrease.Text = "−";
            btnDecrease.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btnDecrease.Size = new Size(35, 35);
            btnDecrease.Location = new Point(0, 0);
            btnDecrease.Click += (s, e) =>
            {
                if (item.Quantity > 1)
                {
                    cartService.UpdateQuantity(item.Id, item.Quantity - 1);
                    ShowCart();
                }
            };

            var lblQuantity = new Label();
            lblQuantity.Text = item.Quantity.ToString();
            lblQuantity.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblQuantity.TextAlign = ContentAlignment.MiddleCenter;
            lblQuantity.Size = new Size(50, 35);
            lblQuantity.Location = new Point(45, 0);
            lblQuantity.BorderStyle = BorderStyle.FixedSingle;

            var btnIncrease = new Button();
            btnIncrease.Text = "+";
            btnIncrease.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btnIncrease.Size = new Size(35, 35);
            btnIncrease.Location = new Point(105, 0);
            btnIncrease.Click += (s, e) =>
            {
                cartService.UpdateQuantity(item.Id, item.Quantity + 1);
                ShowCart();
            };

            quantityPanel.Controls.Add(btnDecrease);
            quantityPanel.Controls.Add(lblQuantity);
            quantityPanel.Controls.Add(btnIncrease);

            // Кнопка удаления
            var btnDelete = new Button();
            btnDelete.Text = "🗑️ Удалить";
            btnDelete.Font = new Font("Segoe UI", 11);
            btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Size = new Size(100, 35);
            btnDelete.Location = new Point(670, 40);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Click += (s, e) =>
            {
                cartService.RemoveFromCart(item.Id);
                ShowCart();
            };

            panel.Controls.Add(lblName);
            panel.Controls.Add(lblPrice);
            panel.Controls.Add(lblTotal);
            panel.Controls.Add(quantityPanel);
            panel.Controls.Add(btnDelete);

            return panel;
        }

        private void ShowOrders()
        {
            ClearContentPanel();
            UpdatePageTitle("МОИ ЗАКАЗЫ");

            var ordersPanel = new Panel();
            ordersPanel.Dock = DockStyle.Fill;
            ordersPanel.BackColor = Color.White;
            ordersPanel.AutoScroll = true;

            var titleLabel = new Label();
            titleLabel.Text = "История заказов";
            titleLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(44, 62, 80);
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(20, 20);

            ordersPanel.Controls.Add(titleLabel);

            // Загрузка заказов пользователя
            var currentUser = AuthService.Instance.CurrentUser;
            var orders = _dataService.GetOrdersByUserId(currentUser.Id);

            if (orders.Count == 0)
            {
                var emptyLabel = new Label();
                emptyLabel.Text = "📦\nУ вас еще нет заказов\n\nСделайте первый заказ в нашем магазине!";
                emptyLabel.Font = new Font("Segoe UI", 18, FontStyle.Bold);
                emptyLabel.ForeColor = Color.Gray;
                emptyLabel.TextAlign = ContentAlignment.MiddleCenter;
                emptyLabel.Dock = DockStyle.Fill;
                ordersPanel.Controls.Add(emptyLabel);
            }
            else
            {
                int y = 80;
                foreach (var order in orders.OrderByDescending(o => o.OrderDate))
                {
                    var orderPanel = CreateOrderPanel(order);
                    orderPanel.Location = new Point(20, y);
                    ordersPanel.Controls.Add(orderPanel);
                    y += 180;
                }
            }

            contentPanel.Controls.Add(ordersPanel);
            SelectNavButton(btnOrders);
        }

        private Panel CreateOrderPanel(Order order)
        {
            var panel = new Panel();
            panel.Size = new Size(800, 160);
            panel.BackColor = Color.FromArgb(250, 250, 250);
            panel.BorderStyle = BorderStyle.FixedSingle;

            // Номер заказа и дата
            var lblOrderInfo = new Label();
            lblOrderInfo.Text = $"Заказ #{order.Id} от {order.OrderDate:dd.MM.yyyy HH:mm}";
            lblOrderInfo.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblOrderInfo.Location = new Point(20, 20);
            lblOrderInfo.Size = new Size(500, 30);

            // Статус заказа
            var lblStatus = new Label();
            lblStatus.Text = $"Статус: {GetStatusText(order.Status)}";
            lblStatus.Font = new Font("Segoe UI", 12);
            lblStatus.Location = new Point(20, 60);
            lblStatus.ForeColor = GetStatusColor(order.Status);

            // Сумма заказа
            var lblAmount = new Label();
            lblAmount.Text = $"Сумма: {order.TotalAmount:C}";
            lblAmount.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblAmount.Location = new Point(20, 90);
            lblAmount.ForeColor = Color.FromArgb(46, 204, 113);

            // Адрес доставки
            var lblAddress = new Label();
            lblAddress.Text = $"Адрес: {order.ShippingAddress}";
            lblAddress.Font = new Font("Segoe UI", 11);
            lblAddress.Location = new Point(20, 120);
            lblAddress.ForeColor = Color.Gray;
            lblAddress.Size = new Size(500, 30);

            // Кнопка деталей
            var btnDetails = new Button();
            btnDetails.Text = "Подробнее";
            btnDetails.Font = new Font("Segoe UI", 11);
            btnDetails.BackColor = Color.FromArgb(52, 152, 219);
            btnDetails.ForeColor = Color.White;
            btnDetails.FlatStyle = FlatStyle.Flat;
            btnDetails.FlatAppearance.BorderSize = 0;
            btnDetails.Size = new Size(120, 35);
            btnDetails.Location = new Point(650, 60);
            btnDetails.Cursor = Cursors.Hand;
            btnDetails.Click += (s, e) => ShowOrderDetails(order);

            panel.Controls.Add(lblOrderInfo);
            panel.Controls.Add(lblStatus);
            panel.Controls.Add(lblAmount);
            panel.Controls.Add(lblAddress);
            panel.Controls.Add(btnDetails);

            return panel;
        }

        private string GetStatusText(OrderStatus status)
        {
            switch (status)
            {
                case OrderStatus.Pending: return "Ожидает обработки";
                case OrderStatus.Processing: return "В обработке";
                case OrderStatus.Shipped: return "Отправлен";
                case OrderStatus.Delivered: return "Доставлен";
                case OrderStatus.Cancelled: return "Отменен";
                default: return status.ToString();
            }
        }

        private Color GetStatusColor(OrderStatus status)
        {
            switch (status)
            {
                case OrderStatus.Pending: return Color.FromArgb(241, 196, 15);
                case OrderStatus.Processing: return Color.FromArgb(52, 152, 219);
                case OrderStatus.Shipped: return Color.FromArgb(155, 89, 182);
                case OrderStatus.Delivered: return Color.FromArgb(46, 204, 113);
                case OrderStatus.Cancelled: return Color.FromArgb(231, 76, 60);
                default: return Color.Black;
            }
        }

        private void ShowProfile()
        {
            ClearContentPanel();
            UpdatePageTitle("МОЙ ПРОФИЛЬ");

            var profilePanel = new Panel();
            profilePanel.Dock = DockStyle.Fill;
            profilePanel.BackColor = Color.White;
            profilePanel.AutoScroll = true;

            var currentUser = AuthService.Instance.CurrentUser;

            // Карточка профиля
            var profileCard = new Panel();
            profileCard.Size = new Size(600, 400);
            profileCard.Location = new Point(100, 50);
            profileCard.BackColor = Color.White;
            profileCard.BorderStyle = BorderStyle.FixedSingle;

            // Аватар
            var avatarPanel = new Panel();
            avatarPanel.Size = new Size(120, 120);
            avatarPanel.Location = new Point(40, 40);
            avatarPanel.BackColor = Color.FromArgb(52, 152, 219);
            avatarPanel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.FillEllipse(Brushes.White, 10, 10, 100, 100);

                var initials = GetUserInitials(currentUser.Username);
                using (var font = new Font("Segoe UI", 36, FontStyle.Bold))
                {
                    var size = e.Graphics.MeasureString(initials, font);
                    e.Graphics.DrawString(initials, font, Brushes.Black,
                        60 - size.Width / 2, 60 - size.Height / 2);
                }
            };

            // Информация о пользователе
            int infoTop = 40;
            int infoLeft = 200;

            var lblUsername = CreateProfileLabel($"Имя пользователя: {currentUser.Username}", infoLeft, infoTop);
            infoTop += 40;

            var lblEmail = CreateProfileLabel($"Email: {currentUser.Email}", infoLeft, infoTop);
            infoTop += 40;

            var lblRole = CreateProfileLabel($"Роль: {currentUser.Role}", infoLeft, infoTop);
            infoTop += 40;

            var lblRegDate = CreateProfileLabel($"Дата регистрации: {currentUser.RegistrationDate:dd.MM.yyyy}", infoLeft, infoTop);
            infoTop += 60;

            // Статистика
            var statsPanel = new Panel();
            statsPanel.Size = new Size(520, 100);
            statsPanel.Location = new Point(40, 200);
            statsPanel.BackColor = Color.FromArgb(245, 245, 245);
            statsPanel.BorderStyle = BorderStyle.FixedSingle;

            var ordersCount = _dataService.GetOrdersByUserId(currentUser.Id).Count;
            var lblStats = new Label();
            lblStats.Text = $"📊 Статистика:\n\n" +
                           $"🛒 Заказов: {ordersCount}\n" +
                           $"⭐ Ваш статус: {(ordersCount > 10 ? "Постоянный клиент" : "Новый клиент")}";
            lblStats.Font = new Font("Segoe UI", 12);
            lblStats.Location = new Point(20, 20);
            lblStats.AutoSize = true;

            statsPanel.Controls.Add(lblStats);

            // Кнопки действий
            var btnChangePassword = new Button();
            btnChangePassword.Text = "Сменить пароль";
            btnChangePassword.Font = new Font("Segoe UI", 12);
            btnChangePassword.BackColor = Color.FromArgb(52, 152, 219);
            btnChangePassword.ForeColor = Color.White;
            btnChangePassword.FlatStyle = FlatStyle.Flat;
            btnChangePassword.FlatAppearance.BorderSize = 0;
            btnChangePassword.Size = new Size(180, 45);
            btnChangePassword.Location = new Point(40, 320);
            btnChangePassword.Cursor = Cursors.Hand;

            var btnEditProfile = new Button();
            btnEditProfile.Text = "Редактировать профиль";
            btnEditProfile.Font = new Font("Segoe UI", 12);
            btnEditProfile.BackColor = Color.FromArgb(46, 204, 113);
            btnEditProfile.ForeColor = Color.White;
            btnEditProfile.FlatStyle = FlatStyle.Flat;
            btnEditProfile.FlatAppearance.BorderSize = 0;
            btnEditProfile.Size = new Size(180, 45);
            btnEditProfile.Location = new Point(240, 320);
            btnEditProfile.Cursor = Cursors.Hand;

            var btnContactSupport = new Button();
            btnContactSupport.Text = "Связаться с поддержкой";
            btnContactSupport.Font = new Font("Segoe UI", 12);
            btnContactSupport.BackColor = Color.FromArgb(155, 89, 182);
            btnContactSupport.ForeColor = Color.White;
            btnContactSupport.FlatStyle = FlatStyle.Flat;
            btnContactSupport.FlatAppearance.BorderSize = 0;
            btnContactSupport.Size = new Size(180, 45);
            btnContactSupport.Location = new Point(440, 320);
            btnContactSupport.Cursor = Cursors.Hand;

            profileCard.Controls.Add(avatarPanel);
            profileCard.Controls.Add(lblUsername);
            profileCard.Controls.Add(lblEmail);
            profileCard.Controls.Add(lblRole);
            profileCard.Controls.Add(lblRegDate);
            profileCard.Controls.Add(statsPanel);
            profileCard.Controls.Add(btnChangePassword);
            profileCard.Controls.Add(btnEditProfile);
            profileCard.Controls.Add(btnContactSupport);

            profilePanel.Controls.Add(profileCard);
            contentPanel.Controls.Add(profilePanel);
            SelectNavButton(btnProfile);
        }

        private Label CreateProfileLabel(string text, int left, int top)
        {
            var label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", 14);
            label.ForeColor = Color.FromArgb(44, 62, 80);
            label.AutoSize = true;
            label.Location = new Point(left, top);
            return label;
        }

        private string GetUserInitials(string username)
        {
            if (string.IsNullOrEmpty(username)) return "?";
            return username.Substring(0, 1).ToUpper();
        }

        private void ShowMap()
        {
            ClearContentPanel();
            UpdatePageTitle("НАШИ МАГАЗИНЫ");

            var mapPanel = new Panel();
            mapPanel.Dock = DockStyle.Fill;
            mapPanel.BackColor = Color.White;
            mapPanel.AutoScroll = true;

            // Информация о магазинах
            var infoPanel = new Panel();
            infoPanel.Size = new Size(800, 300);
            infoPanel.Location = new Point(50, 30);
            infoPanel.BackColor = Color.FromArgb(245, 245, 245);
            infoPanel.BorderStyle = BorderStyle.FixedSingle;

            var storeInfo = @"🏢 НАШИ МАГАЗИНЫ

📍 Флагманский магазин:
г. Москва, ул. Мебельная, д. 15
Бизнес-центр 'Дубовый', 3 этаж
📞 +7 (495) 123-45-67

📍 Магазин на Арбате:
г. Москва, ул. Арбат, д. 42
🕐 10:00 - 22:00
📞 +7 (495) 987-65-43

📍 Магазин в ТЦ 'Мега':
Московская обл., г. Химки, ул. Мегапарк, 1
🕐 9:00 - 21:00
📞 +7 (495) 555-44-33

⏰ Общие часы работы:
Понедельник-Пятница: 9:00 - 20:00
Суббота-Воскресенье: 10:00 - 18:00

🚚 Бесплатная доставка при заказе от 10 000 ₽";

            var lblStoreInfo = new Label();
            lblStoreInfo.Text = storeInfo;
            lblStoreInfo.Font = new Font("Segoe UI", 12);
            lblStoreInfo.Location = new Point(20, 20);
            lblStoreInfo.AutoSize = false;
            lblStoreInfo.Size = new Size(760, 260);

            infoPanel.Controls.Add(lblStoreInfo);

            // Карта (упрощенная)
            var mapPicturePanel = new Panel();
            mapPicturePanel.Size = new Size(800, 400);
            mapPicturePanel.Location = new Point(50, 350);
            mapPicturePanel.BackColor = Color.White;
            mapPicturePanel.BorderStyle = BorderStyle.FixedSingle;
            mapPicturePanel.Paint += MapPicturePanel_Paint;

            mapPanel.Controls.Add(infoPanel);
            mapPanel.Controls.Add(mapPicturePanel);
            contentPanel.Controls.Add(mapPanel);
            SelectNavButton(btnMap);
        }

        private void MapPicturePanel_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            // Рисуем упрощенную карту Москвы
            using (var pen = new Pen(Color.Gray, 2))
            {
                // Кольцевая дорога
                g.DrawEllipse(pen, 100, 100, 600, 300);

                // Радиальные дороги
                g.DrawLine(pen, 400, 250, 400, 50);  // Север
                g.DrawLine(pen, 400, 250, 400, 450); // Юг
                g.DrawLine(pen, 400, 250, 200, 250); // Запад
                g.DrawLine(pen, 400, 250, 600, 250); // Восток
            }

            // Магазины (точки)
            var stores = new[]
            {
                new { Name = "Флагманский", X = 400, Y = 250, Color = Color.Red },
                new { Name = "Арбат", X = 300, Y = 150, Color = Color.Blue },
                new { Name = "Мега", X = 500, Y = 350, Color = Color.Green }
            };

            foreach (var store in stores)
            {
                // Точка магазина
                g.FillEllipse(new SolidBrush(store.Color), store.X - 10, store.Y - 10, 20, 20);
                g.DrawEllipse(Pens.Black, store.X - 10, store.Y - 10, 20, 20);

                // Название магазина
                using (var font = new Font("Arial", 10, FontStyle.Bold))
                {
                    g.DrawString(store.Name, font, Brushes.Black, store.X - 30, store.Y + 15);
                }
            }

            // Легенда
            using (var font = new Font("Arial", 10))
            {
                g.DrawString("📍 Наши магазины:", font, Brushes.Black, 20, 20);
                g.FillEllipse(Brushes.Red, 20, 45, 12, 12);
                g.DrawString("- Флагманский магазин", font, Brushes.Black, 40, 43);

                g.FillEllipse(Brushes.Blue, 20, 65, 12, 12);
                g.DrawString("- Магазин на Арбате", font, Brushes.Black, 40, 63);

                g.FillEllipse(Brushes.Green, 20, 85, 12, 12);
                g.DrawString("- Магазин в ТЦ 'Мега'", font, Brushes.Black, 40, 83);
            }
        }

        private void ShowAdminPanel()
        {
            var adminForm = new AdminForm();
            adminForm.ShowDialog();
        }

        private void ShowCheckoutForm()
        {
            if (cartService == null || cartService.GetTotalItems() == 0)
            {
                MessageBox.Show("Корзина пуста. Добавьте товары перед оформлением заказа.",
                    "Корзина пуста", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var checkoutForm = new CheckoutForm(cartService);
            if (checkoutForm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Заказ успешно оформлен! Вы можете отслеживать его статус в разделе 'Мои заказы'.",
                    "Заказ оформлен", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowOrders(); // Переходим к заказам после оформления
            }
        }

        private void ShowOrderDetails(Order order)
        {
            var detailsForm = new Form
            {
                Text = $"Детали заказа #{order.Id}",
                Size = new Size(600, 500),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.White,
                FormBorderStyle = FormBorderStyle.FixedDialog
            };

            var detailsText = $"Заказ #{order.Id}\n\n" +
                             $"Дата: {order.OrderDate:dd.MM.yyyy HH:mm}\n" +
                             $"Статус: {GetStatusText(order.Status)}\n" +
                             $"Сумма: {order.TotalAmount:C}\n" +
                             $"Адрес доставки: {order.ShippingAddress}\n\n" +
                             "Состав заказа:\n";

            foreach (var item in order.Items)
            {
                var furniture = _dataService.GetFurnitureById(item.FurnitureId);
                detailsText += $"- {furniture?.Name ?? "Товар"} x{item.Quantity} - {item.Price * item.Quantity:C}\n";
            }

            var textBox = new TextBox
            {
                Text = detailsText,
                Multiline = true,
                ReadOnly = true,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.None,
                ScrollBars = ScrollBars.Vertical
            };

            detailsForm.Controls.Add(textBox);
            detailsForm.ShowDialog();
        }

        private void RefreshCurrentPage()
        {
            var currentButton = GetSelectedNavButton();
            if (currentButton == btnCatalog) ShowCatalog();
            else if (currentButton == btnCart) ShowCart();
            else if (currentButton == btnOrders) ShowOrders();
            else if (currentButton == btnProfile) ShowProfile();
            else if (currentButton == btnMap) ShowMap();
        }

        private void ShowSearchDialog()
        {
            var searchForm = new Form
            {
                Text = "Поиск товаров",
                Size = new Size(400, 150),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog
            };

            // ИСПРАВЛЕНО: используем PlaceholderTextBox вместо стандартного TextBox
            var txtSearch = new PlaceholderTextBox();
            txtSearch.Font = new Font("Segoe UI", 12);
            txtSearch.Location = new Point(20, 20);
            txtSearch.Size = new Size(340, 30);
            txtSearch.PlaceholderText = "Введите название товара...";

            var btnSearch = new Button
            {
                Text = "Найти",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Size = new Size(100, 35),
                Location = new Point(140, 70),
                Cursor = Cursors.Hand
            };

            btnSearch.Click += (s, e) =>
            {
                // Здесь можно добавить логику поиска
                MessageBox.Show($"Поиск: {txtSearch.Text}", "Результаты поиска");
                searchForm.Close();
            };

            searchForm.Controls.Add(txtSearch);
            searchForm.Controls.Add(btnSearch);
            searchForm.ShowDialog();
        }

        private void ShowHelp()
        {
            MessageBox.Show(
                "📱 Добро пожаловать в приложение Мебельного магазина!\n\n" +
                "Основные функции:\n" +
                "• 📦 Каталог - просмотр и поиск товаров\n" +
                "• 🛒 Корзина - управление покупками\n" +
                "• 📋 Мои заказы - история заказов\n" +
                "• 👤 Профиль - личные данные\n" +
                "• 📍 Карта - наши магазины\n\n" +
                "Для сворачивания боковой панели нажмите кнопку ◀ вверху слева.",
                "Справка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ClearContentPanel()
        {
            contentPanel.Controls.Clear();
        }

        private void UpdatePageTitle(string title)
        {
            foreach (Control control in rightPanel.Controls)
            {
                if (control is Panel panel && panel.Dock == DockStyle.Top)
                {
                    foreach (Control ctrl in panel.Controls)
                    {
                        if (ctrl.Tag?.ToString() == "pageTitle" && ctrl is Label label)
                        {
                            label.Text = title;
                            break;
                        }
                    }
                    break;
                }
            }
        }

        private void SelectNavButton(Button selectedButton)
        {
            // Сброс стиля всех кнопок
            var navButtons = new[] { btnCatalog, btnCart, btnOrders, btnProfile, btnMap, btnAdmin, btnLogout };
            foreach (var btn in navButtons.Where(b => b != null))
            {
                btn.BackColor = Color.Transparent;
                btn.Font = new Font("Segoe UI", 12);
            }

            // Выделение выбранной кнопки
            if (selectedButton != null)
            {
                selectedButton.BackColor = Color.FromArgb(41, 128, 185);
                selectedButton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            }
        }

        private Button GetSelectedNavButton()
        {
            var navButtons = new[] { btnCatalog, btnCart, btnOrders, btnProfile, btnMap };
            foreach (var btn in navButtons)
            {
                if (btn.BackColor == Color.FromArgb(41, 128, 185))
                    return btn;
            }
            return btnCatalog;
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти из системы?", "Выход",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                AuthService.Instance.Logout();

                var loginForm = new LoginForm();
                loginForm.Show();
                this.Close();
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

            if (cartUpdateTimer != null)
                cartUpdateTimer.Stop();
        }
    }
}