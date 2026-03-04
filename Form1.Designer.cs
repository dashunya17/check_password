namespace check
{
    partial class Form1
    {
        private TextBox txtPassword;
        private TextBox txtResult;
        private Button btnCheck;
        private Button btnClear;
        private Label lblPassword;
        private Label lblResult;

        private void InitializeComponent()
        {
            this.Text = "Проверка пароля";
            this.Size = new Size(350, 300);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Пароль
            lblPassword = new Label();
            lblPassword.Text = "Введите пароль:";
            lblPassword.Location = new Point(30, 30);
            lblPassword.Size = new Size(100, 20);

            txtPassword = new TextBox();
            txtPassword.Location = new Point(140, 27);
            txtPassword.Size = new Size(150, 20);
            txtPassword.UseSystemPasswordChar = false;

            // Кнопки
            btnCheck = new Button();
            btnCheck.Text = "Проверить";
            btnCheck.Location = new Point(30, 70);
            btnCheck.Size = new Size(120, 30);
            btnCheck.Click += Check;

            btnClear = new Button();
            btnClear.Text = "Очистить";
            btnClear.Location = new Point(170, 70);
            btnClear.Size = new Size(120, 30);
            btnClear.Click += Clear;

            // Результат
            lblResult = new Label();
            lblResult.Text = "Результат:";
            lblResult.Location = new Point(30, 120);
            lblResult.Size = new Size(100, 20);

            txtResult = new TextBox();
            txtResult.Location = new Point(30, 145);
            txtResult.Size = new Size(260, 20);
            txtResult.Multiline = true;
            txtResult.Height = 100;
            txtResult.ReadOnly = true;

            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnCheck);
            this.Controls.Add(btnClear);
            this.Controls.Add(lblResult);
            this.Controls.Add(txtResult);
        }
    }
}