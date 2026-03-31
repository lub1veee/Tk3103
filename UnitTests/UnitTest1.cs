using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tk3103;

namespace UnitTests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void Triangle_ReturnsCorrectPerimeter()
        {
            double result = FigureCalculator.Calculate("Треугольник", new[] { 3.0, 4.0, 5.0 });
            Assert.AreEqual(12.0, result, 0.001);
        }

        [TestMethod]
        public void Triangle_NotEnoughValues_ReturnsZero()
        {
            double result = FigureCalculator.Calculate("Треугольник", new[] { 3.0, 4.0 });
            Assert.AreEqual(0.0, result);
        }

        [TestMethod]
        public void Circle_ReturnsCorrectCircumference()
        {
            double result = FigureCalculator.Calculate("Круг", new[] { 5.0 });
            Assert.AreEqual(2 * Math.PI * 5.0, result, 0.001);
        }

        [TestMethod]
        public void Circle_NoValues_ReturnsZero()
        {
            double result = FigureCalculator.Calculate("Круг", new double[0]);
            Assert.AreEqual(0.0, result);
        }

        [TestMethod]
        public void Rectangle_ReturnsCorrectPerimeter()
        {
            double result = FigureCalculator.Calculate("Прямоугольник", new[] { 4.0, 6.0 });
            Assert.AreEqual(20.0, result, 0.001);
        }

        [TestMethod]
        public void Rectangle_NotEnoughValues_ReturnsZero()
        {
            double result = FigureCalculator.Calculate("Прямоугольник", new[] { 4.0 });
            Assert.AreEqual(0.0, result);
        }

        [TestMethod]
        public void UnknownFigure_ReturnsZero()
        {
            double result = FigureCalculator.Calculate("Ромб", new[] { 5.0 });
            Assert.AreEqual(0.0, result);
        }

        [TestMethod]
        public void Validate_AllPositive_ReturnsTrue()
        {
            bool result = FigureCalculator.ValidateValues(new[] { 1.0, 2.0, 3.0 });
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void Validate_ZeroValue_ReturnsFalse()
        {
            bool result = FigureCalculator.ValidateValues(new[] { 0.0, 2.0 });
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Validate_NegativeValue_ReturnsFalse()
        {
            bool result = FigureCalculator.ValidateValues(new[] { -1.0, 2.0 });
            Assert.IsFalse(result);
        }
    }
}
