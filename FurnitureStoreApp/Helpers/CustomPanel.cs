using System;
using System.Drawing;
using System.Windows.Forms;

namespace FurnitureStoreApp.Helpers
{
    public class CustomPanel : Panel
    {
        private Color borderColor = Color.Silver;
        private int borderWidth = 1;

        public Color BorderColor
        {
            get { return borderColor; }
            set
            {
                borderColor = value;
                this.Invalidate();
            }
        }

        public int BorderWidth
        {
            get { return borderWidth; }
            set
            {
                borderWidth = value;
                this.Invalidate();
            }
        }

        public CustomPanel()
        {
            this.DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (borderWidth > 0)
            {
                using (var pen = new Pen(borderColor, borderWidth))
                {
                    var rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
                    e.Graphics.DrawRectangle(pen, rect);
                }
            }
        }
    }
}