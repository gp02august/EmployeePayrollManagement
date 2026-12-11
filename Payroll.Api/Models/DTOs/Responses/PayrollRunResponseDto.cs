namespace Payroll.Api.Models.DTOs.Responses
{
    public class PayrollRunResponseDto
    {
        public long RunId { get; set; }

        public int Month { get; set; }

        public int Year { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset? FinalizedAt { get; set; }

        public PagedResponseDto<PayrollDetailResponseDto> Employees { get; set; } = new();
    }
}
