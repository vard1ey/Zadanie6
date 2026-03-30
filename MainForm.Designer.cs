namespace Zadanie6
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnTask1;
        private Button btnTask2;
        private Button btnTask3;
        private Label lblTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnTask1 = new Button();
            btnTask2 = new Button();
            btnTask3 = new Button();
            lblTitle = new Label();
            SuspendLayout();

            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(50, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(180, 20);
            lblTitle.Text = "Выберите задачу:";

            btnTask1.Location = new System.Drawing.Point(50, 60);
            btnTask1.Name = "btnTask1";
            btnTask1.Size = new System.Drawing.Size(200, 40);
            btnTask1.Text = "Задача 1";
            btnTask1.Click += btnTask1_Click;

            btnTask2.Location = new System.Drawing.Point(50, 110);
            btnTask2.Name = "btnTask2";
            btnTask2.Size = new System.Drawing.Size(200, 40);
            btnTask2.Text = "Задача 2";
            btnTask2.Click += btnTask2_Click;

            btnTask3.Location = new System.Drawing.Point(50, 160);
            btnTask3.Name = "btnTask3";
            btnTask3.Size = new System.Drawing.Size(200, 40);
            btnTask3.Text = "Задача 3";
            btnTask3.Click += btnTask3_Click;

            ClientSize = new System.Drawing.Size(300, 260);
            Controls.Add(lblTitle);
            Controls.Add(btnTask1);
            Controls.Add(btnTask2);
            Controls.Add(btnTask3);
            Text = "Меню задач";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}