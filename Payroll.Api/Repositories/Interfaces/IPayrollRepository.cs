using Payroll.Api.Models.DTOs.Responses;

namespace Payroll.Api.Repositories.Interfaces
{
    public interface IPayrollRepository
    {
        Task<long> RunPayrollAsync(int month, int year);

        Task<PayrollRunResponseDto?> GetPayrollByMonthYearAsync(
            int month,
            int year,
            int pageNumber,
            int pageSize);

        Task<PayslipResponseDto?> GetPayslipAsync(
            long runId,
            long employeeId);
    }
}
