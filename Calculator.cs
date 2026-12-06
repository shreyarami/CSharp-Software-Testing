namespace CalculatorModule;

/// <summary>
/// Provides basic arithmetic operations with input validation and overflow checking.
/// </summary>
public class Calculator
{
    public int Add(int a, int b) => checked(a + b);

    public int Subtract(int a, int b) => checked(a - b);

    public int Multiply(int a, int b) => checked(a * b);

    public double Divide(double a, double b)
    {
        if (double.IsNaN(a) || double.IsNaN(b) ||
            double.IsInfinity(a) || double.IsInfinity(b))
        {
            throw new ArgumentException("Inputs must be finite numbers.");
        }

        if (b == 0)
            throw new DivideByZeroException("The divisor cannot be zero.");

        return a / b;
    }
}
