using Microsoft.VisualStudio.TestTools.UnitTesting;
using CalculatorApp;
using System;

namespace CalculatorApp.Tests
{
    [TestClass]
    public class CalculatorTests
    {
        private Calculator _calculator = null!;

        [TestInitialize]
        public void Setup()
        {
            _calculator = new Calculator();
        }

        // 1. Тест сложения двух чисел
        [TestMethod]
        public void Add_TwoNumbers_ReturnsSum()
        {
            double result = _calculator.Add(10, 5);
            Assert.AreEqual(15, result);
        }

        // 2. Тест вычитания двух чисел
        [TestMethod]
        public void Subtract_TwoNumbers_ReturnsDifference()
        {
            double result = _calculator.Subtract(10, 5);
            Assert.AreEqual(5, result);
        }

        // 3. Тест умножения двух чисел
        [TestMethod]
        public void Multiply_TwoNumbers_ReturnsProduct()
        {
            double result = _calculator.Multiply(10, 5);
            Assert.AreEqual(50, result);
        }

        // 4. Тест деления двух чисел
        [TestMethod]
        public void Divide_TwoNumbers_ReturnsQuotient()
        {
            double result = _calculator.Divide(10, 5);
            Assert.AreEqual(2, result);
        }

        // 5. Тест деления на ноль
        [TestMethod]
        public void Divide_ByZero_ThrowsException()
        {
            bool exceptionThrown = false;

            try
            {
                _calculator.Divide(10, 0);
            }
            catch (DivideByZeroException)
            {
                exceptionThrown = true;
            }

            Assert.IsTrue(exceptionThrown, "Деление на ноль должно вызвать исключение");
        }
    }
}