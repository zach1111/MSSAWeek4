namespace Assignment4._1._2
/*
 * 2. Create an interface for ICalculator for methods like add, subtract, divide, multiply and implement them in a class: Math.
 * Use winforms to design a simple calculator with textboxes and buttons . Use the above designed interface in the calculator.
 */
{

    public partial class Form1 : Form
    {
        private readonly ICalculator calculator = new Math();

        public Form1()
        {
            InitializeComponent();
            
                        btnAdd.Click += (_, _) => Calculate(calculator.Add);
                        btnSubtract.Click += (_, _) => Calculate(calculator.Subtract);
                        btnMultiply.Click += (_, _) => Calculate(calculator.Multiply);
                        btnDivide.Click += (_, _) => Calculate(calculator.Divide);

                        txtResult.ReadOnly = true;
        }
        public interface ICalculator
    {
        double Add(double a, double b);
        double Subtract(double a, double b);
        double Multiply(double a, double b);
        double Divide(double a, double b);
    }

    public class Math : ICalculator
    {
        public double Add(double a, double b) => a + b;
        public double Subtract(double a, double b) => a - b;
        public double Multiply(double a, double b) => a * b;

        public double Divide(double a, double b)
        {
            if (b == 0)
                throw new DivideByZeroException("Cannot divide by zero.");

            return a / b;
        }
    }

   

        private void Calculate(Func<double, double, double> operation)
        {
            if (!double.TryParse(txtFirstNumber.Text, out double first) ||
                !double.TryParse(txtSecondNumber.Text, out double second))
            {
                MessageBox.Show("Enter valid numbers in both fields.");
                return;
            }

            try
            {
                txtResult.Text = operation(first, second).ToString();
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}