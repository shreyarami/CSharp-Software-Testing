using CalculatorModule;
using Xunit;

namespace CalculatorModule.Tests;

public class CalculatorTests
{
    private readonly Calculator _calculator = new();

    [Theory]
    [InlineData(2, 3, 5)]
    [InlineData(-2, 3, 1)]
    [InlineData(0, 0, 0)]
    public void Add_ReturnsExpectedResult(int a, int b, int expected)
        => Assert.Equal(expected, _calculator.Add(a, b));

    [Theory]
    [InlineData(8, 3, 5)]
    [InlineData(3, 8, -5)]
    [InlineData(0, 0, 0)]
    public void Subtract_ReturnsExpectedResult(int a, int b, int expected)
        => Assert.Equal(expected, _calculator.Subtract(a, b));

    [Theory]
    [InlineData(4, 3, 12)]
    [InlineData(-4, 3, -12)]
    [InlineData(0, 9, 0)]
    public void Multiply_ReturnsExpectedResult(int a, int b, int expected)
        => Assert.Equal(expected, _calculator.Multiply(a, b));

    [Theory]
    [InlineData(10, 2, 5)]
    [InlineData(9, 2, 4.5)]
    [InlineData(-8, 2, -4)]
    public void Divide_ReturnsExpectedResult(double a, double b, double expected)
        => Assert.Equal(expected, _calculator.Divide(a, b), 10);

    [Fact]
    public void Divide_ByZero_ThrowsDivideByZeroException()
        => Assert.Throws<DivideByZeroException>(() => _calculator.Divide(10, 0));

    [Fact]
    public void Add_Overflow_ThrowsOverflowException()
        => Assert.Throws<OverflowException>(() => _calculator.Add(int.MaxValue, 1));

    [Fact]
    public void Subtract_Underflow_ThrowsOverflowException()
        => Assert.Throws<OverflowException>(() => _calculator.Subtract(int.MinValue, 1));

    [Fact]
    public void Multiply_Overflow_ThrowsOverflowException()
        => Assert.Throws<OverflowException>(() => _calculator.Multiply(int.MaxValue, 2));

    [Theory]
    [InlineData(double.NaN, 2)]
    [InlineData(2, double.PositiveInfinity)]
    public void Divide_NonFiniteInput_ThrowsArgumentException(double a, double b)
        => Assert.Throws<ArgumentException>(() => _calculator.Divide(a, b));
}
