namespace Payroll.Api.Models.Entities
{
    public class Employee
    {
        public long EmployeeId { get; set; }

        public string EmployeeCode { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public long DepartmentId { get; set; }

        public decimal BasicSalary { get; set; }

        public bool IsActive { get; set; }

        public DateOnly HireDate { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
    }
}
