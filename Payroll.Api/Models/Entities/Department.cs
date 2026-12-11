namespace Payroll.Api.Models.Entities
{
    public class Department
    {
        public long DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }
    }
}
