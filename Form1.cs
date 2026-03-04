namespace check
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Check (object sender, EventArgs e)
        {
            string password = txtPassword.Text;

            bool length = CheckPasswordLength(password);
            bool digits = CheckPasswordDigits(password);


            ShowPasswordStrength(length, digits);
        }

        private bool CheckPasswordLength(string password)
        {
            return password.Length >= 8;
        }

        private bool CheckPasswordDigits(string password)
        {
            for (int i = 0; i < password.Length; i++)
            {
                char symbol = password[i]; 

                if (symbol >= '0' && symbol <= '9')
                {
                    return true;  
                }
            }

            return false;
        }

        private void ShowPasswordStrength(bool length, bool digits)
        {
            string strength = "";
            string lengthMessage = "";
            string digitsMessage = "";

            if (length && digits)
            {
                strength = "Надёжный";
            }
            else if (length || digits)
            {
                strength = "Средний";

                if (!length)
                    lengthMessage = "Не хватает длины (нужно ≥ 8 символов)";

                if (!digits)
                    digitsMessage = "Не хватает цифр (нужна хотя бы 1)";
            }
            else
            {
                strength = "Слабый";
                lengthMessage = "Не хватает длины (нужно ≥ 8 символов)";
                digitsMessage = "Не хватает цифр (нужна хотя бы 1)";
            }

            txtResult.Clear();

            if (!string.IsNullOrEmpty(lengthMessage))
                txtResult.Text += $"• {lengthMessage}\r\n";

            if (!string.IsNullOrEmpty(digitsMessage))
                txtResult.Text += $"• {digitsMessage}\r\n";

            txtResult.Text += $"Оценка: {strength}";
        }

        private void Clear(object sender, EventArgs e)
        {
            txtPassword.Clear();
            txtResult.Clear();
        }
    }
}