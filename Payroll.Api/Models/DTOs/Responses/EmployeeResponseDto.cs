namespace Payroll.Api.Models.DTOs.Responses
{
    public class EmployeeResponseDto
    {
        public long EmployeeId { get; set; }

        public string EmployeeCode { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string DepartmentName { get; set; } = string.Empty;

        public decimal BasicSalary { get; set; }

        public bool IsActive { get; set; }

        public DateOnly HireDate { get; set; }
    }
}
