using System;
using System.Windows.Forms;

namespace Zadanie6
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            // Способ 1: с использованием new
            Point p1 = new Point();
            p1.X = 10;
            p1.Y = 20;

            // Способ 2: без new
            Point p2;
            p2.X = 5;
            p2.Y = 7;

            lblResult.Text += "Создание точек:\n";
            lblResult.Text += "p1 (с new): " + p1.PrintCoordinates() + "\n";
            lblResult.Text += "p2 (без new): " + p2.PrintCoordinates() + "\n\n";

            // Вызов Move для p1
            lblResult.Text += "После вызова Move(5, -3) для p1:\n";
            p1.Move(5, -3);
            lblResult.Text += p1.PrintCoordinates() + "\n";
        }
    }
}