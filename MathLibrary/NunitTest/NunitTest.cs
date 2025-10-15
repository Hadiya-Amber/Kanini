using NUnit.Framework;
using MathLibrary;

namespace NUnitTest
{
    public class NunitTest
    {
        private MathOperations math;

        [SetUp]
        public void Setup()
        {
            math = new MathOperations();
        }

        [Test]
        public void Test_Add()
        {
            Assert.AreEqual(15, math.Add(10, 5));
        }

        [TestCase(20, 5, 15)]
        [TestCase(100, 30, 70)]
        public void Test_Subtract(int a, int b, int expected)
        {
            Assert.AreEqual(expected, math.Subtract(a, b));
        }

        [Test]
        public void Test_Multiply()
        {
            Assert.AreEqual(50, math.Multiply(10, 5));
        }

        [TestCase(10, 2, 5)]
        [TestCase(100, 10, 10)]
        public void Test_Divide_Valid(int a, int b, int expected)
        {
            Assert.AreEqual(expected, math.Divide(a, b));
        }

        [Test]
        public void Test_Divide_ByZero_Throws()
        {
            Assert.Throws<DivideByZeroException>(() => math.Divide(10, 0));
        }
    }
}
