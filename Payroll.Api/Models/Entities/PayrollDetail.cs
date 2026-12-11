namespace Payroll.Api.Models.Entities
{
    public class PayrollDetail
    {
        public long PayrollDetailId { get; set; }

        public long RunId { get; set; }

        public long EmployeeId { get; set; }

        public string EmployeeName { get; set; } = string.Empty;

        public decimal BasicSalary { get; set; }

        public short WorkingDays { get; set; }

        public short DaysPresent { get; set; }

        public decimal GrossPay { get; set; }

        public decimal PfDeduction { get; set; }

        public decimal ProfessionalTax { get; set; }

        public decimal NetPay { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
    }
}
