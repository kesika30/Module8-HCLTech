using Xunit;
using System;
using Module8;

namespace Module8_unittest
{
    public class DiscountCalculatorTests
    {
        DiscountCalculator calculator = new DiscountCalculator();

        [Fact]
        public void StandardDiscount()
        {
            decimal result = calculator.CalculateFinalPrice(1000m, 10m);

            Assert.Equal(900m, result);
        }

        [Fact]
        public void ZeroDiscount()
        {
            decimal result = calculator.CalculateFinalPrice(1000m, 0m);

            Assert.Equal(1000m, result);
        }

        [Fact]
        public void InvalidDiscount()
        {
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(1000m, 120m));
        }

        [Fact]
        public void NegativePrice()
        {
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(-500m, 10m));
        }
    }
}