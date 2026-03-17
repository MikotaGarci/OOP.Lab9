using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Lab09
{
    public partial class Form1 : Form
    {
        // Змінні для малювання
        float a = 2.0f; // Коефіцієнт
        bool isDrawing = false;
        int scale = 40; // Масштаб: 1 = 40 пікселів екрану

        public Form1()
        {
            InitializeComponent();
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            if (float.TryParse(txtA.Text, out float parsedA))
            {
                a = parsedA;
                isDrawing = true;
                pbGraph.Invalidate();
            }
            else
            {
                MessageBox.Show("Помилка! Введіть коректне число для 'a'.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Обробка події малювання
        private void pbGraph_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias; // Згладжування ліній

            int W = pbGraph.Width;
            int H = pbGraph.Height;
            int cx = W / 2; // Центр по X
            int cy = H / 2; // Центр по Y

            // Осі координат
            Pen axisPen = new Pen(Color.Black, 2);
            g.DrawLine(axisPen, 0, cy, W, cy); // Вісь X
            g.DrawLine(axisPen, cx, 0, cx, H); // Вісь Y

            // Стрілочки на кінцях осей
            g.DrawLine(axisPen, W - 10, cy - 5, W, cy);
            g.DrawLine(axisPen, W - 10, cy + 5, W, cy);
            g.DrawLine(axisPen, cx - 5, 10, cx, 0);
            g.DrawLine(axisPen, cx + 5, 10, cx, 0);

            // Написи осей та розмітка
            Font font = new Font("Arial", 9, FontStyle.Bold);
            g.DrawString("X", font, Brushes.Black, W - 20, cy + 10);
            g.DrawString("Y", font, Brushes.Black, cx + 10, 5);
            g.DrawString("0", font, Brushes.Black, cx + 2, cy + 2);

            // Насічки по X
            for (int i = 1; i < W / scale / 2; i++)
            {
                g.DrawLine(Pens.Gray, cx + i * scale, cy - 3, cx + i * scale, cy + 3);
                g.DrawString(i.ToString(), font, Brushes.Black, cx + i * scale - 5, cy + 5);
                g.DrawLine(Pens.Gray, cx - i * scale, cy - 3, cx - i * scale, cy + 3);
                g.DrawString((-i).ToString(), font, Brushes.Black, cx - i * scale - 10, cy + 5);
            }
            // Насічки по Y
            for (int i = 1; i < H / scale / 2; i++)
            {
                g.DrawLine(Pens.Gray, cx - 3, cy - i * scale, cx + 3, cy - i * scale);
                g.DrawString(i.ToString(), font, Brushes.Black, cx + 5, cy - i * scale - 5);
                g.DrawLine(Pens.Gray, cx - 3, cy + i * scale, cx + 3, cy + i * scale);
                g.DrawString((-i).ToString(), font, Brushes.Black, cx + 5, cy + i * scale - 5);
            }

            // Графік функції
            if (isDrawing)
            {
                List<PointF> points = new List<PointF>();

                double step = 0.02; // Для плавності кривої
                for (double t = -1.5; t <= 1.5; t += step)
                {
                    // Рівняння  x = a * tg(t), y = a * cos^2(t)
                    double mathX = a * Math.Tan(t);
                    double mathY = a * Math.Pow(Math.Cos(t), 2);

                    // Переводимо математичні координати у координати
                    float screenX = (float)(cx + mathX * scale);
                    float screenY = (float)(cy - mathY * scale); // Мінус, бо вісь Y йде вниз

                    // Зберігаємо точку
                    if (screenX > -1000 && screenX < W + 1000)
                    {
                        points.Add(new PointF(screenX, screenY));
                    }
                }

                // Малюємо лінію по зібраних точках
                if (points.Count > 1)
                {
                    Pen graphPen = new Pen(Color.Red, 3); // Червона лінія
                    g.DrawCurve(graphPen, points.ToArray());
                }
            }
        }
    }
}