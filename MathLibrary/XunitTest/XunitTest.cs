using Xunit;
using MathLibrary;

namespace XUnitTest
{
    public class XunitTest
    {
        private readonly MathOperations math;

        public XunitTest()
        {
            math = new MathOperations();
        }

        [Fact]
        public void Add_ReturnsSum()
        {
            Assert.Equal(15, math.Add(10, 5));
        }

        [Theory]
        [InlineData(20, 5, 15)]
        [InlineData(100, 30, 70)]
        public void Subtract_ReturnsCorrectResult(int a, int b, int expected)
        {
            Assert.Equal(expected, math.Subtract(a, b));
        }

        [Fact]
        public void Multiply_ReturnsProduct()
        {
            Assert.Equal(50, math.Multiply(10, 5));
        }

        [Theory]
        [InlineData(10, 2, 5)]
        [InlineData(100, 10, 10)]
        public void Divide_ValidInputs_ReturnsQuotient(int a, int b, int expected)
        {
            Assert.Equal(expected, math.Divide(a, b));
        }

        [Fact]
        public void Divide_ByZero_Throws()
        {
            Assert.Throws<DivideByZeroException>(() => math.Divide(10, 0));
        }
    }
}
