using System;
using System.Drawing;
using System.Windows.Forms;

namespace FurnitureStoreApp.Helpers
{
    public class SimplePlaceholderTextBox : TextBox
    {
        private string placeholderText = "";
        private Color placeholderColor = Color.Gray;
        private Color normalColor = SystemColors.WindowText;
        private bool isPlaceholderActive = false;

        public string PlaceholderText
        {
            get => placeholderText;
            set
            {
                placeholderText = value;
                UpdatePlaceholder();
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

        public SimplePlaceholderTextBox()
        {
            normalColor = ForeColor;

            // Обработчики событий
            this.Enter += OnEnter;
            this.Leave += OnLeave;
            this.TextChanged += OnTextChanged;

            // Изначально показываем placeholder если текст пустой
            UpdatePlaceholder();
        }

        private void OnEnter(object sender, EventArgs e)
        {
            if (isPlaceholderActive)
            {
                this.Text = "";
                this.ForeColor = normalColor;
                isPlaceholderActive = false;
            }
        }

        private void OnLeave(object sender, EventArgs e)
        {
            UpdatePlaceholder();
        }

        private void OnTextChanged(object sender, EventArgs e)
        {
            // Если текст был удален и мы потеряли фокус, показываем placeholder
            if (string.IsNullOrEmpty(this.Text) && !this.Focused)
            {
                UpdatePlaceholder();
            }
        }

        private void UpdatePlaceholder()
        {
            if (string.IsNullOrEmpty(this.Text) && !this.Focused && !string.IsNullOrEmpty(placeholderText))
            {
                if (!isPlaceholderActive)
                {
                    this.Text = placeholderText;
                    this.ForeColor = placeholderColor;
                    isPlaceholderActive = true;
                }
            }
            else if (isPlaceholderActive && !string.IsNullOrEmpty(this.Text))
            {
                // Если пользователь начал вводить текст, скрываем placeholder
                this.ForeColor = normalColor;
                isPlaceholderActive = false;
            }
        }

        // Свойство для получения реального текста
        public string RealText
        {
            get => isPlaceholderActive ? "" : this.Text;
            set
            {
                if (string.IsNullOrEmpty(value) && !this.Focused)
                {
                    this.Text = placeholderText;
                    this.ForeColor = placeholderColor;
                    isPlaceholderActive = true;
                }
                else
                {
                    this.Text = value;
                    this.ForeColor = normalColor;
                    isPlaceholderActive = false;
                }
            }
        }

        // Переопределяем Text свойство
        public new string Text
        {
            get => RealText;
            set => RealText = value;
        }

        // Метод для очистки с показом placeholder
        public void ClearWithPlaceholder()
        {
            if (this.Focused)
            {
                this.Text = "";
            }
            else
            {
                this.RealText = "";
            }
        }

        // Метод для проверки, показывает ли поле placeholder
        public bool IsShowingPlaceholder()
        {
            return isPlaceholderActive;
        }

        // Метод для принудительного обновления placeholder
        public void RefreshPlaceholder()
        {
            UpdatePlaceholder();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
        }
    }
}