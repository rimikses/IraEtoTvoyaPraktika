using System;
using System.Drawing;
using System.Windows.Forms;

namespace FurnitureStoreApp.Helpers
{
    public class CustomButton : Button
    {
        public CustomButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.FromArgb(52, 152, 219);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10, FontStyle.Bold);
            Cursor = Cursors.Hand;
            Size = new Size(150, 40);
            Margin = new Padding(10);
        }
    }
}