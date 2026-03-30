using System;
using System.Windows.Forms;

namespace Zadanie6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            Book book = new Book();
            book.title = "Мастер и Маргарита";
            book.author = "Михаил Булгаков";
            book.year = 1967;

            lblResult.Text += "Метод:\n";
            lblResult.Text += book.DisplayInfo() + "\n\n";
            lblResult.Text += "Поля по отдельности:\n";
            lblResult.Text += $"Название: {book.title}\n";
            lblResult.Text += $"Автор: {book.author}\n";
            lblResult.Text += $"Год: {book.year}";
        }
    }
}