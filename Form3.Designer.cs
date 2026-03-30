namespace Zadanie6
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnShow;
        private Label lblResult;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnShow = new Button();
            lblResult = new Label();
            SuspendLayout();

            btnShow.Location = new System.Drawing.Point(30, 30);
            btnShow.Name = "btnShow";
            btnShow.Size = new System.Drawing.Size(200, 40);
            btnShow.TabIndex = 1;
            btnShow.Text = "Показать точки";
            btnShow.Click += btnShow_Click;

            lblResult.AutoSize = false;
            lblResult.Location = new System.Drawing.Point(30, 90);
            lblResult.Name = "lblResult";
            lblResult.Size = new System.Drawing.Size(400, 200);
            lblResult.TabIndex = 0;

            ClientSize = new System.Drawing.Size(480, 330);
            Controls.Add(lblResult);
            Controls.Add(btnShow);
            Text = "Задача 3 - Структура Точка";
            ResumeLayout(false);
        }
    }
}