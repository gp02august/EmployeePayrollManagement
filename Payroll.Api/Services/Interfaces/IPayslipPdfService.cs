using Payroll.Api.Models.DTOs.Responses;

namespace Payroll.Api.Services.Interfaces
{
    public interface IPayslipPdfService
    {
        byte[] GeneratePayslipPdf(PayslipResponseDto payslip);
    }
}
