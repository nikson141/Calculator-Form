namespace Calculator
{
    public partial class Form1 : Form
    {
        double firstNumber = 0;
        string operation = ""; // მხოლოდ ოპერაცია (+, -, *, /)
        bool isNewNumber = true;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
        }

        // ციფრების ღილაკები - ერთი მეთოდი ყველასთვის
        private void Number_Click(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                if (isNewNumber || txtDisplay.Text == "0")
                {
                    txtDisplay.Text = btn.Text;
                    isNewNumber = false;
                }
                else
                {
                    txtDisplay.Text += btn.Text;
                }
            }
        }

        // ოპერაციის ღილაკები (+, -, *, /)
        private void Operation_Click(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                // თუ უკვე არის ოპერაცია, ჯერ გამოვთვალოთ
                if (!string.IsNullOrEmpty(operation) && !isNewNumber)
                {
                    Calculate();
                }

                firstNumber = Convert.ToDouble(txtDisplay.Text);
                operation = btn.Text;
                isNewNumber = true;
            }
        }

        // ტოლობის ღილაკი
        private void btnEqual_Click(object sender, EventArgs e)
        {
            Calculate();
        }

        // გამოთვლის მეთოდი
        private void Calculate()
        {
            if (string.IsNullOrEmpty(operation) || isNewNumber)
                return;

            double secondNumber = Convert.ToDouble(txtDisplay.Text);
            double result = 0;

            switch (operation)
            {
                case "+":
                    result = firstNumber + secondNumber;
                    break;
                case "-":
                    result = firstNumber - secondNumber;
                    break;
                case "*":
                    result = firstNumber * secondNumber;
                    break;
                case "/":
                    if (secondNumber == 0)
                    {
                        MessageBox.Show("0-ზე გაყოფა არ შეიძლება!");
                        Clear_Click(null, null);
                        return;
                    }
                    result = firstNumber / secondNumber;
                    break;
            }

            txtDisplay.Text = result.ToString();
            firstNumber = result;
            operation = "";
            isNewNumber = true;
        }

        // წერტილის ღილაკი
        private void btnDot_Click(object sender, EventArgs e)
        {
            if (isNewNumber)
            {
                txtDisplay.Text = "0.";
                isNewNumber = false;
            }
            else if (!txtDisplay.Text.Contains("."))
            {
                txtDisplay.Text += ".";
            }
        }

        // C (Clear) - ყველაფრის გასუფთავება
        private void Clear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            firstNumber = 0;
            operation = "";
            isNewNumber = true;
        }

        // CE (Clear Entry) - მხოლოდ მიმდინარე ციფრის გასუფთავება
        private void Clear_Entry(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            isNewNumber = true;
        }

        // Backspace
        private void Backspace_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text.Length > 1)
            {
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
            }
            else
            {
                txtDisplay.Text = "0";
            }
        }
    }
}