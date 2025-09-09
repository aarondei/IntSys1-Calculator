namespace Calculator
{
    public partial class Form1 : Form
    {
        string currentInput = "";
        double result = 0;
        string operation = "";
        bool operationPending = false;

        bool errorState = false;
        Button[] opButtons = new Button[4];

        public Form1()
        {
            InitializeComponent();
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            resultBox.ReadOnly = true;

            opButtons[0] = button16; // +
            opButtons[1] = button8;  // -
            opButtons[2] = button2;  // *
            opButtons[3] = button4;  // /
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            currentInput = "";
            result = 0;
            operation = "";
            operationPending = false;
            resultBox.Text = "0";
            errorState = false;

            resetOpButtonColors();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void numberButtonClicked(object sender)
        {
            if (errorState) return;

            Button btn = (Button)sender;
            currentInput += btn.Text;

            if (currentInput.Length > 3)
            {
                string[] parts = currentInput.Split('.');
                parts[0] = String.Format("{0:n0}", double.Parse(parts[0]));
                currentInput = String.Join(".", parts);
            }

            resultBox.Text = currentInput;
        }

        private void resetOpButtonColors()
        {
            foreach (Button btn in opButtons)
            {
                if (btn.BackColor.Name != "LightGreen")
                {
                    btn.BackColor = Color.LightGreen;
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            numberButtonClicked(sender);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {
            numberButtonClicked(sender);
        }

        private void button12_Click(object sender, EventArgs e)
        {
            numberButtonClicked(sender);
        }

        private void button14_Click(object sender, EventArgs e)
        {
            numberButtonClicked(sender);
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (currentInput == "") return;
            numberButtonClicked(sender);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            numberButtonClicked(sender);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            numberButtonClicked(sender);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            numberButtonClicked(sender);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            numberButtonClicked(sender);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            numberButtonClicked(sender);
        }

        private void evaluate()
        {
            if (operationPending)
            {
                double secondInput = double.Parse(currentInput);
                switch (operation)
                {
                    case "+":
                        result += secondInput;
                        break;
                    case "-":
                        result -= secondInput;
                        break;
                    case "*":
                        result *= secondInput;
                        break;
                    case "/":
                        if (secondInput != 0)
                        {
                            result /= (float)secondInput;
                        }
                        else
                        {
                            resultBox.Text = "Error";
                            result = 0;
                            errorState = true;
                            return;
                        }
                        break;
                }

                result = Math.Round(result, 5);

                // Separate hundreds with commas
                string str = result.ToString();
                if (str.Length > 3)
                {
                    string[] parts = str.Split('.');
                    parts[0] = String.Format("{0:n0}", double.Parse(parts[0]));
                    str = String.Join(".", parts);
                }

                resultBox.Text = str;
                currentInput = "";

                resetOpButtonColors();
            }
        }

        private void operationButtonClicked(object sender)
        {
            if (errorState || currentInput == "") return;

            if (operationPending)
            {
                evaluate();
            }

            Button btn = (Button)sender;
            btn.BackColor = Color.ForestGreen;
            operation = btn.Text;

            if (!operationPending)
            {
                result = double.Parse(currentInput);
                currentInput = "";
                operationPending = true;
            }
        }

        private void button16_Click(object sender, EventArgs e)
        {
            operationButtonClicked(sender);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            operationButtonClicked(sender);
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            operationButtonClicked(sender);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            operationButtonClicked(sender);
        }

        private void button17_Click(object sender, EventArgs e)
        {
            if (errorState || currentInput == "") return;
            evaluate();
            operationPending = false;

            if (result != 0)
                currentInput = result.ToString();
            else
                currentInput = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!errorState && currentInput != "")
            {
                currentInput = currentInput.Remove(currentInput.Length - 1);

                if (currentInput == "")
                    resultBox.Text = "0";
                else
                    resultBox.Text = currentInput;
            }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            if (errorState) return;

            Button btn = (Button)sender;

            if (currentInput.Length == 0 || !currentInput.Contains('.'))
            {
                if (currentInput.Length == 0)
                    currentInput = "0";

                currentInput += btn.Text;
                resultBox.Text = currentInput;
            }
        }
    }
}