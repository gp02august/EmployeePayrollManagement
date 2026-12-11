namespace Payroll.Api.Helpers
{
    public class PayrollCalculator
    {
        public static decimal CalculateNetPay(
            decimal grossPay,
            decimal pfDeduction,
            decimal proffessionalTax)
        {
            return grossPay - pfDeduction - proffessionalTax;
        }
    }
}
