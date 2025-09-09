using System.Linq.Expressions;
using System.Collections.Generic;

namespace CS345_Calculator
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        // Attributes 
        enum Operations { ADD, SUBTRACT, MULTIPLY, DIVIDE, NONE, EQUALS };
        string finalValue = "0";
        string initialValue = "0";
        bool isContinous = false;
        char equaloperation;
        double initial;

        List<string> numbers = new List<string>();
        Stack<char> operations = new Stack<char>();

        // Forms 
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        // Special Buttons
        private void ac_button(object sender, EventArgs e)
        {
            textBox1.Clear();
            initialValue = "0";
            labelValue.Text = initialValue;
            finalValue = "0";
            numbers.Clear();
            operations.Clear();
        }

        private void back_buttonClick(object sender, EventArgs e)
        {
            if (initialValue.Length > 1)
                initialValue = initialValue.Remove(initialValue.Length - 1, 1);
            else
                initialValue = "0";

            labelValue.Text = initialValue;
        }
        private void equals_buttonClick(object sender, EventArgs e)
        {
            if (operations.Count == 0 && numbers.Count == 0)
            {
                textBox1.Text = initialValue + "=";
                labelValue.Text = initialValue;
                isContinous = true;
                return;
            }

            double a = 0;
            if (operations.Count > 0) { equaloperation = operations.Pop(); }
            if (initialValue == "0")
            {
                a = Convert.ToDouble(numbers[numbers.Count - 1]);
                numbers.RemoveAt(numbers.Count - 1);

                double res;
                switch (equaloperation)
                {
                    case '+':
                        res = a + initial;
                        numbers.Add(Convert.ToString(res));
                        break;
                    case '-':
                        res = a - initial;
                        numbers.Add(Convert.ToString(res));
                        break;
                    case '*':
                        res = a * initial;
                        numbers.Add(Convert.ToString(res));
                        break;
                    case '/':
                        if (a == 0)
                        {
                            textBox1.Text = "Error: Divide by 0";
                            numbers.Add(Convert.ToString("0"));
                            newEquation(); return;
                        }
                        res = a / initial;
                        numbers.Add(Convert.ToString(res));
                        break;
                }

                textBox1.Text = a + " " + equaloperation + " " + initial + "=";
                labelValue.Text = numbers.Last();
                isContinous = true;
                return;
            }
            else
            {

                numbers.Add(initialValue);
                char operate = equaloperation;
                initialValue = "0";

                a = Convert.ToDouble(numbers[numbers.Count - 1]);
                numbers.RemoveAt(numbers.Count - 1);
                double b = Convert.ToDouble(numbers[numbers.Count - 1]);
                numbers.RemoveAt(numbers.Count - 1);
                initial = a;
                double res;
                switch (operate)
                {
                    case '+':
                        res = a + b;
                        numbers.Add(Convert.ToString(res));
                        break;
                    case '-':
                        res = b - a;
                        numbers.Add(Convert.ToString(res));
                        break;
                    case '*':
                        res = a * b;
                        numbers.Add(Convert.ToString(res));
                        break;
                    case '/':
                        if (a == 0)
                        {
                            textBox1.Text = "Error: Divide by 0";
                            numbers.Add(Convert.ToString("0"));
                            newEquation(); return;
                        }
                        res = b / a;
                        numbers.Add(Convert.ToString(res));
                        break;
                }

                textBox1.Text = b + " " + equaloperation + " " + a + "=";
                labelValue.Text = "Answer: " + numbers.Last();

            }

            print();
            string result = numbers.Last();
            initialValue = "0";         
            numbers.Clear();            
            numbers.Add(result);
            isContinous = true;
        }
        private void decimalpoint_buttonClick(object sender, EventArgs e)
        {
            continueCheck();
            if (!initialValue.Contains('.'))
                initialValue += ".";
            else
                initialValue = "0.";

            labelValue.Text = initialValue;
        }
        private void sign_buttonClick(object sender, EventArgs e)
        {
            if(initialValue == "0")
            {
                labelValue.Text = initialValue;
                return;
            }
            initialValue = Convert.ToString(Convert.ToDouble(initialValue) * - 1);
            labelValue.Text = initialValue;
        }

        private void print()
        {
            string str = "row:";
            for (int i = 0; i < numbers.Count; i++)
            {
                str += numbers[i] + ",";
            }
            str = "\n";
            //errorTracking.Text = str;
        }

        // Operation Buttons

        private void operate(char operation)
        {
            if (operations.Count == 0)
            {
                if (!isContinous)
                {
                    numbers.Add(initialValue);
                    textBox1.Text = initialValue + operation;
                    initialValue = "0";
                } else
                {
                    textBox1.Text = numbers.Last() + operation;
                    initialValue = "0";
                    isContinous = false;
                }
                if(operations.Count == 0) operations.Push(operation);
                if (operation != operations.Peek()) {
                    operations.Clear();
                    operations.Push(operation); }
            }
            else
            {
                numbers.Add(initialValue);
                char operate = operations.Pop();
                operations.Push(operation);
                initialValue = "0";

                double a = Convert.ToDouble(numbers[numbers.Count - 1]);
                numbers.RemoveAt(numbers.Count - 1);
                double b = Convert.ToDouble(numbers[numbers.Count - 1]);
                numbers.RemoveAt(numbers.Count - 1);
                double res;
                switch (operate)
                {
                    case '+':
                        res = a + b;
                        numbers.Add(Convert.ToString(res));
                        break;
                    case '-':
                        res = b - a;
                        numbers.Add(Convert.ToString(res));
                        break;
                    case '*':
                        res = a * b;
                        numbers.Add(Convert.ToString(res));
                        break;
                    case '/':
                        if (a == 0)
                        {
                            textBox1.Text = "Error: Divide by 0";
                            numbers.Add(Convert.ToString("0"));
                            newEquation(); return;
                        }
                        res = b / a;
                        numbers.Add(Convert.ToString(res));
                        break;
                }

                textBox1.Text = numbers.Last() + " " + operation;
                labelValue.Text = "Answer: " + numbers.Last();
                isContinous = false;
            }
        }
        private void add_buttonClick(object sender, EventArgs e)
        {
            operate('+');
        }
        private void minus_buttonClicked(object sender, EventArgs e)
        {
            operate('-');
        }
        private void multiplication_buttonClick(object sender, EventArgs e)
        {
            operate('*');
        }
        private void division_buttonClick(object sender, EventArgs e)
        {
            operate('/');
        }

        // Number Values 
        private void zero_buttonClick(object sender, EventArgs e)
        {
            continueCheck();
            if (initialValue == "0")
                initialValue = "0";
            else
                initialValue += "0";


            labelValue.Text = initialValue;
        }

        private void one_buttonClick(object sender, EventArgs e)
        {
            continueCheck();
            if (initialValue == "0")
                initialValue = "1";
            else
                initialValue += "1";

            labelValue.Text = initialValue;
        }

        private void two_buttonClick(object sender, EventArgs e)
        {
            continueCheck();
            if (initialValue == "0")
                initialValue = "2";
            else
                initialValue += "2";

            labelValue.Text = initialValue;
        }

        private void three_buttonClick(object sender, EventArgs e)
        {
            continueCheck();
            if (initialValue == "0")
                initialValue = "3";
            else
                initialValue += "3";

            labelValue.Text = initialValue;
        }

        private void four_buttonClick(object sender, EventArgs e)
        {
            continueCheck();
            if (initialValue == "0")
                initialValue = "4";
            else
                initialValue += "4";

            labelValue.Text = initialValue;
        }

        private void five_buttonClick(object sender, EventArgs e)
        {
            continueCheck();
            if (initialValue == "0")
                initialValue = "5";
            else
                initialValue += "5";

            labelValue.Text = initialValue;
        }

        private void six_buttonClick(object sender, EventArgs e)
        {
            continueCheck();
            if (initialValue == "0")
                initialValue = "6";
            else
                initialValue += "6";

            labelValue.Text = initialValue;
        }

        private void seven_buttonClick(object sender, EventArgs e)
        {
            continueCheck();
            if (initialValue == "0")
                initialValue = "7";
            else
                initialValue += "7";

            labelValue.Text = initialValue;
        }

        private void eight_buttonClick(object sender, EventArgs e)
        {
            continueCheck();
            if (initialValue == "0")
                initialValue = "8";
            else
                initialValue += "8";

            labelValue.Text = initialValue;
        }

        private void nine_buttonClick(object sender, EventArgs e)
        {
            continueCheck();
            if (initialValue == "0")
                initialValue = "9";
            else
                initialValue += "9";

            labelValue.Text = initialValue;
        }

        // Helper Functions 
        private void newEquation()
        {
            initialValue = "0";
            labelValue.Text = initialValue;
            finalValue = "0";
        }
        private void continueCheck()
        {
            if (isContinous)
            {
                textBox1.Clear();
                initialValue = "0";
                labelValue.Text = initialValue;
                finalValue = initialValue;
                isContinous = false;
            }
        }
        private void printError(object sender, EventArgs e)
        {}













        private void one_button(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button15_Click(object sender, EventArgs e)
        {

        }


    }
}
