namespace Payroll.Api.Models.Entities
{
    public class PayrollRun
    {
        public long RunId { get; set; }

        public short PayrollMonth { get; set; }

        public short PayrollYear { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset? FinalizedAt { get; set; }
    }
}
