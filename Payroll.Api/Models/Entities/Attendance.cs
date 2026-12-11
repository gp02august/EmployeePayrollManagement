namespace Payroll.Api.Models.Entities
{
    public class Attendance
    {
        public long AttendanceId { get; set; }

        public long EmployeeId { get; set; }

        public short AttendanceMonth { get; set; }

        public short AttendanceYear { get; set; }

        public short WorkingDays { get; set; }

        public short DaysPresent { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
    }
}
