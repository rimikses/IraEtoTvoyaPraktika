using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;

namespace FurnitureStoreApp.Services
{
    public class CaptchaService
    {
        private Random random = new Random();

        public string GenerateCaptchaCode(int length = 6)
        {
            // УБИРАЕМ СЛОЖНЫЕ СИМВОЛЫ: 0, O, 1, I, l
            // Оставляем только понятные буквы и цифры
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            // Можно также добавить строчные буквы:
            // const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789";

            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public Image GenerateCaptchaImage(string captchaCode, int width = 250, int height = 60)
        {
            var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

                // Градиентный фон
                var gradientBrush = new LinearGradientBrush(
                    new Rectangle(0, 0, width, height),
                    Color.FromArgb(245, 245, 245),
                    Color.FromArgb(230, 230, 230),
                    LinearGradientMode.Vertical);

                graphics.FillRectangle(gradientBrush, 0, 0, width, height);

                // Уменьшаем количество помех
                for (int i = 0; i < 15; i++) // было 30
                {
                    var pen = new Pen(GetRandomColor(80), 1);
                    int x = random.Next(width);
                    int y = random.Next(height);
                    graphics.DrawEllipse(pen, x, y, 1, 1); // уменьшаем точки
                }

                // Уменьшаем количество линий помех
                for (int i = 0; i < 1; i++) // было 3
                {
                    var pen = new Pen(GetRandomColor(40), 0.5f); // тоньше и прозрачнее
                    graphics.DrawLine(pen,
                        random.Next(width), random.Next(height),
                        random.Next(width), random.Next(height));
                }

                // Рисуем текст с минимальными искажениями
                using (var font = new Font("Arial", 28, FontStyle.Bold))
                {
                    // Основной текст (убираем искажения для каждой буквы)
                    var textBrush = new LinearGradientBrush(
                        new Rectangle(0, 0, width, height),
                        Color.FromArgb(52, 152, 219),
                        Color.FromArgb(41, 128, 185),
                        LinearGradientMode.Vertical);

                    // Убираем индивидуальные смещения букв
                    float letterWidth = (width - 20) / captchaCode.Length;
                    float x = (width - (captchaCode.Length * letterWidth)) / 2;

                    for (int i = 0; i < captchaCode.Length; i++)
                    {
                        // Минимальное смещение только по Y (без вращения)
                        float yOffset = random.Next(-2, 2); // было (-5, 5)

                        // Рисуем символ ровно
                        graphics.DrawString(captchaCode[i].ToString(), font, textBrush,
                            x, height / 2 - 20 + yOffset);

                        // Смещаем позицию для следующего символа
                        x += letterWidth;
                    }
                }

                // Добавляем рамку
                using (var borderPen = new Pen(Color.FromArgb(200, 200, 200), 1))
                {
                    graphics.DrawRectangle(borderPen, 0, 0, width - 1, height - 1);
                }
            }

            return bitmap;
        }

        private Color GetRandomColor(int alpha = 255)
        {
            return Color.FromArgb(alpha,
                random.Next(150, 200),
                random.Next(150, 200),
                random.Next(150, 200));
        }
    }
}