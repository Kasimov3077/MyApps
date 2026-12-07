namespace MyApps
{
    public partial class Form1 : Form
    {
        double FirstValue;
        string arithmetic = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Digit_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            if (txtDisplay.Text == "0" || txtDisplay.Text == "НЕ ДОПУСТИМАЯ ОПЕРАЦИЯ")
            {
                txtDisplay.Text = "";
            }
            txtDisplay.Text = txtDisplay.Text + b.Text;
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            FirstValue = Convert.ToDouble(txtDisplay.Text);
            txtDisplay.Text = "0";
            arithmetic = "+";
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            FirstValue = Convert.ToDouble(txtDisplay.Text);
            txtDisplay.Text = "0";
            arithmetic = "-";
        }

        private void btnMul_Click(object sender, EventArgs e)
        {
            FirstValue = Convert.ToDouble(txtDisplay.Text);
            txtDisplay.Text = "0";
            arithmetic = "*";
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            FirstValue = Convert.ToDouble(txtDisplay.Text);
            txtDisplay.Text = "0";
            arithmetic = "/";
        }

        private void btnDot_Click(object sender, EventArgs e)
        {
            if (!txtDisplay.Text.Contains(","))
            {
                txtDisplay.Text = txtDisplay.Text + ",";
            }
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
        }

        private void btnEq_Click(object sender, EventArgs e)
        {
            double SecondValue;
            double outcome;

            SecondValue = Convert.ToDouble(txtDisplay.Text);

            if (arithmetic == "+")
            {
                outcome = (FirstValue + SecondValue);
                txtDisplay.Text = Convert.ToString(outcome);
                FirstValue = outcome;
            }
            if (arithmetic == "-")
            {
                outcome = (FirstValue - SecondValue);
                txtDisplay.Text = Convert.ToString(outcome);
                FirstValue = outcome;
            }
            if (arithmetic == "*")
            {
                outcome = (FirstValue * SecondValue);
                txtDisplay.Text = Convert.ToString(outcome);
                FirstValue = outcome;
            }
            if (arithmetic == "/")
            {
                if (SecondValue == 0)
                {
                    txtDisplay.Text = "НЕ ДОПУСТИМАЯ ОПЕРАЦИЯ";
                }
                else
                {
                    outcome = FirstValue / SecondValue;
                    txtDisplay.Text = Convert.ToString(outcome);
                    FirstValue = outcome;
                }
            }
        }
    }
}