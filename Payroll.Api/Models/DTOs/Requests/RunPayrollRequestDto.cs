using System.ComponentModel.DataAnnotations;

namespace Payroll.Api.Models.DTOs.Requests
{
    public class RunPayrollRequestDto
    {
        [Range(1, 12, ErrorMessage = "Month must be between 1 and 12.")]
        public int Month { get; set; }

        [Range(2000, 9999, ErrorMessage = "Year must be between 2000 and 9999.")]
        public int Year { get; set; }
    }
}
