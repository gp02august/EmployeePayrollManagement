using Payroll.Api.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Api.Tests
{
    public class PayrollCalculatorTests
    {
        [Fact]
        public void CalculateNetPay_ShouldReturnCorrectNetPay()
        {
            // Arrange
            decimal grossPay = 28571.43m;
            decimal pfDeduction = 3600m;
            decimal professionalTax = 200m;

            decimal expectedNetPay = 24771.43m;

            // Act
            decimal actualNetPay = PayrollCalculator.CalculateNetPay(
                grossPay,
                pfDeduction,
                professionalTax);

            // Assert
            Assert.Equal(expectedNetPay, actualNetPay);
        }

        [Fact]
        public void CalculateNetPay_ShouldReturnNegativeValue_WhenDeductionsExceedGrossPay()
        {
            // Arrange
            decimal grossPay = 0m;
            decimal pfDeduction = 3000m;
            decimal professionalTax = 200m;

            decimal expectedNetPay = -3200m;

            // Act
            decimal actualNetPay = PayrollCalculator.CalculateNetPay(
                grossPay,
                pfDeduction,
                professionalTax);

            // Assert
            Assert.Equal(expectedNetPay, actualNetPay);
        }
    }
}
