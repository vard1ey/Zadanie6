using System;
using System.Windows.Forms;

namespace Zadanie6
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            BankAccount account = new BankAccount();
            account.accountNumber = "1234567890";

            lblResult.Text += $"Номер счета: {account.accountNumber}\n";
            lblResult.Text += $"Начальный баланс: {account.balance}\n\n";

            lblResult.Text += account.Deposit(500) + "\n";
            lblResult.Text += account.Withdraw(200) + "\n";
            lblResult.Text += account.Withdraw(400) + "\n\n";

            lblResult.Text += $"Итоговый баланс: {account.balance}";
        }
    }
}