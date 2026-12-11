namespace Payroll.Api.Models.DTOs.Responses
{
    public class PayslipResponseDto
    {
        public long RunId { get; set; }

        public int Month { get; set; }

        public int Year { get; set; }

        public string EmployeeCode { get; set; } = string.Empty;

        public string EmployeeName { get; set; } = string.Empty;

        public string DepartmentName { get; set; } = string.Empty;

        public decimal BasicSalary { get; set; }

        public short WorkingDays { get; set; }

        public short DaysPresent { get; set; }

        public decimal GrossPay { get; set; }

        public decimal PfDeduction { get; set; }

        public decimal ProfessionalTax { get; set; }

        public decimal NetPay { get; set; }

        public DateTimeOffset? FinalizedAt { get; set; }
    }
}
