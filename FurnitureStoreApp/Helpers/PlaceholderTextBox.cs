using System;
using System.Drawing;
using System.Windows.Forms;

namespace FurnitureStoreApp.Helpers
{
    public class PlaceholderTextBox : TextBox
    {
        private string placeholderText = "";
        private Color placeholderColor = Color.Gray;
        private Color normalColor = SystemColors.WindowText;
        private bool isPlaceholderActive = false;
        private bool isSettingText = false;
        private bool selectAllOnMouseUp = false;

        public string PlaceholderText
        {
            get => placeholderText;
            set
            {
                placeholderText = value;
                if (!Focused && string.IsNullOrEmpty(base.Text))
                {
                    ShowPlaceholder();
                }
            }
        }

        public Color PlaceholderColor
        {
            get => placeholderColor;
            set
            {
                placeholderColor = value;
                if (isPlaceholderActive)
                {
                    ForeColor = placeholderColor;
                }
            }
        }

        public PlaceholderTextBox()
        {
            // Сохраняем нормальный цвет текста
            normalColor = ForeColor;

            InitializeEvents();

            // Изначально показываем placeholder если текст пустой
            if (!Focused && string.IsNullOrEmpty(base.Text) && !string.IsNullOrEmpty(placeholderText))
            {
                ShowPlaceholder();
            }
        }

        private void InitializeEvents()
        {
            // Удаляем старые обработчики если есть
            GotFocus -= PlaceholderTextBox_GotFocus;
            LostFocus -= PlaceholderTextBox_LostFocus;
            TextChanged -= PlaceholderTextBox_TextChanged;
            MouseDown -= PlaceholderTextBox_MouseDown;
            MouseUp -= PlaceholderTextBox_MouseUp;
            KeyPress -= PlaceholderTextBox_KeyPress;
            KeyDown -= PlaceholderTextBox_KeyDown;

            // Добавляем новые обработчики
            GotFocus += PlaceholderTextBox_GotFocus;
            LostFocus += PlaceholderTextBox_LostFocus;
            TextChanged += PlaceholderTextBox_TextChanged;
            MouseDown += PlaceholderTextBox_MouseDown;
            MouseUp += PlaceholderTextBox_MouseUp;
            KeyPress += PlaceholderTextBox_KeyPress;
            KeyDown += PlaceholderTextBox_KeyDown;
        }

        private void PlaceholderTextBox_GotFocus(object sender, EventArgs e)
        {
            if (isPlaceholderActive)
            {
                // При получении фокуса очищаем placeholder
                isSettingText = true;
                base.Text = "";
                ForeColor = normalColor;
                isPlaceholderActive = false;
                isSettingText = false;
            }
            else
            {
                // Если не placeholder, но текст есть - выделяем весь текст
                if (!string.IsNullOrEmpty(base.Text))
                {
                    this.SelectAll();
                }
            }
        }

        private void PlaceholderTextBox_LostFocus(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(base.Text) && !string.IsNullOrEmpty(placeholderText))
            {
                ShowPlaceholder();
            }
        }

        private void PlaceholderTextBox_TextChanged(object sender, EventArgs e)
        {
            // Если текст изменился программно и не в режиме placeholder
            if (!isSettingText && !isPlaceholderActive && string.IsNullOrEmpty(base.Text) && !Focused)
            {
                ShowPlaceholder();
            }
        }

        private void PlaceholderTextBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (isPlaceholderActive)
            {
                // При клике на placeholder - устанавливаем флаг для выделения всего текста
                selectAllOnMouseUp = true;
            }
            else if (!string.IsNullOrEmpty(base.Text))
            {
                // Если есть реальный текст и это первый клик - устанавливаем флаг для выделения
                if (this.SelectionLength == 0)
                {
                    selectAllOnMouseUp = true;
                }
            }
        }

        private void PlaceholderTextBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (selectAllOnMouseUp)
            {
                if (isPlaceholderActive)
                {
                    // Очищаем placeholder и выделяем (хотя он уже будет пустым)
                    isSettingText = true;
                    base.Text = "";
                    ForeColor = normalColor;
                    isPlaceholderActive = false;
                    isSettingText = false;
                }
                else
                {
                    // Выделяем весь текст
                    this.SelectAll();
                }

                selectAllOnMouseUp = false;
            }
        }

        private void PlaceholderTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (isPlaceholderActive)
            {
                // Очищаем placeholder при начале ввода
                isSettingText = true;
                base.Text = "";
                ForeColor = normalColor;
                isPlaceholderActive = false;
                isSettingText = false;
            }
        }

        private void PlaceholderTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.A && e.Control)
            {
                // Ctrl+A - выделить все
                this.SelectAll();
                e.Handled = true;
            }
            else if (isPlaceholderActive && e.KeyCode != Keys.Tab)
            {
                // Любая клавиша кроме Tab очищает placeholder
                isSettingText = true;
                base.Text = "";
                ForeColor = normalColor;
                isPlaceholderActive = false;
                isSettingText = false;
            }
        }

        private void ShowPlaceholder()
        {
            if (!string.IsNullOrEmpty(placeholderText) && string.IsNullOrEmpty(base.Text) && !Focused)
            {
                try
                {
                    isSettingText = true;
                    base.Text = placeholderText;
                    ForeColor = placeholderColor;
                    isPlaceholderActive = true;
                }
                finally
                {
                    isSettingText = false;
                }
            }
        }

        private void HidePlaceholder()
        {
            if (isPlaceholderActive)
            {
                try
                {
                    isSettingText = true;
                    base.Text = "";
                    ForeColor = normalColor;
                    isPlaceholderActive = false;
                }
                finally
                {
                    isSettingText = false;
                }
            }
        }

        public override string Text
        {
            get => isPlaceholderActive ? "" : base.Text;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    if (Focused)
                    {
                        // Если поле в фокусе, оставляем пустым
                        try
                        {
                            isSettingText = true;
                            base.Text = "";
                            ForeColor = normalColor;
                            isPlaceholderActive = false;
                        }
                        finally
                        {
                            isSettingText = false;
                        }
                    }
                    else
                    {
                        // Если поле не в фокусе, показываем placeholder
                        ShowPlaceholder();
                    }
                }
                else
                {
                    try
                    {
                        isSettingText = true;
                        base.Text = value;
                        ForeColor = normalColor;
                        isPlaceholderActive = false;

                        // Выделяем весь текст если поле в фокусе
                        if (Focused)
                        {
                            this.SelectAll();
                        }
                    }
                    finally
                    {
                        isSettingText = false;
                    }
                }
            }
        }

        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            if (!Focused && string.IsNullOrEmpty(base.Text) && !string.IsNullOrEmpty(placeholderText))
            {
                ShowPlaceholder();
            }
        }

        // Метод для принудительного показа placeholder
        public void ShowPlaceholderText()
        {
            if (!Focused && string.IsNullOrEmpty(base.Text) && !string.IsNullOrEmpty(placeholderText))
            {
                ShowPlaceholder();
            }
        }

        // Метод для принудительного скрытия placeholder
        public void HidePlaceholderText()
        {
            if (isPlaceholderActive)
            {
                HidePlaceholder();
            }
        }

        // Переопределяем OnEnter для обработки Tab-навигации
        protected override void OnEnter(EventArgs e)
        {
            if (isPlaceholderActive)
            {
                HidePlaceholder();
            }
            else if (!string.IsNullOrEmpty(base.Text))
            {
                // При входе в поле с текстом - выделяем весь текст
                this.SelectAll();
            }

            base.OnEnter(e);
        }

        // Переопределяем OnLeave для восстановления placeholder
        protected override void OnLeave(EventArgs e)
        {
            if (string.IsNullOrEmpty(base.Text) && !string.IsNullOrEmpty(placeholderText))
            {
                ShowPlaceholder();
            }
            base.OnLeave(e);
        }

        // Метод для проверки, является ли текст placeholder'ом
        public bool IsShowingPlaceholder()
        {
            return isPlaceholderActive;
        }

        // Метод для получения реального текста (включая placeholder)
        public string GetDisplayText()
        {
            return base.Text;
        }

        // Метод для проверки, пустое ли поле (без учета placeholder)
        public bool IsEmpty()
        {
            return string.IsNullOrEmpty(isPlaceholderActive ? "" : base.Text);
        }

        // Метод для очистки поля с учетом placeholder
        public void ClearWithPlaceholder()
        {
            if (Focused)
            {
                this.Text = "";
            }
            else
            {
                ShowPlaceholder();
            }
        }

        // Метод для установки текста с автоматическим показом placeholder если пусто
        public void SetTextWithPlaceholder(string text)
        {
            if (string.IsNullOrEmpty(text) && !Focused)
            {
                ShowPlaceholder();
            }
            else
            {
                this.Text = text;
            }
        }

        // Метод для обновления состояния placeholder
        public void UpdatePlaceholderState()
        {
            if (string.IsNullOrEmpty(base.Text) && !Focused && !string.IsNullOrEmpty(placeholderText))
            {
                if (!isPlaceholderActive)
                {
                    ShowPlaceholder();
                }
            }
            else if (isPlaceholderActive)
            {
                HidePlaceholder();
            }
        }

        // Переопределяем OnEnabledChanged для обновления placeholder при изменении состояния
        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            UpdatePlaceholderState();
        }

        // Метод для проверки, заполнено ли поле реальными данными
        public bool HasRealText()
        {
            return !IsEmpty();
        }

        // Метод для получения текста с fallback на placeholder
        public string GetTextOrPlaceholder()
        {
            if (IsEmpty() && !string.IsNullOrEmpty(placeholderText))
            {
                return placeholderText;
            }
            return this.Text;
        }

        // Метод для выделения всего текста
        public void SelectAllText()
        {
            if (!isPlaceholderActive && !string.IsNullOrEmpty(base.Text))
            {
                this.SelectAll();
            }
        }

        // Переопределяем OnMouseClick для обработки кликов
        protected override void OnMouseClick(MouseEventArgs e)
        {
            // При одиночном клике выделяем весь текст
            if (e.Button == MouseButtons.Left && e.Clicks == 1)
            {
                if (!isPlaceholderActive && !string.IsNullOrEmpty(base.Text))
                {
                    // Задержка для выделения после клика
                    this.BeginInvoke((MethodInvoker)delegate
                    {
                        if (this.Focused && this.SelectionLength == 0)
                        {
                            this.SelectAll();
                        }
                    });
                }
            }

            base.OnMouseClick(e);
        }

        // Переопределяем OnDoubleClick для выделения слова при двойном клике
        protected override void OnDoubleClick(EventArgs e)
        {
            if (!isPlaceholderActive)
            {
                base.OnDoubleClick(e);
            }
        }
    }
}