using Payroll.Api.Models.DTOs.Responses;
using Payroll.Api.Repositories.Interfaces;
using Payroll.Api.Services.Interfaces;

namespace Payroll.Api.Services.Implementations
{
    public class PayrollService : IPayrollService
    {
        private readonly IPayrollRepository _payrollRepository;

        public PayrollService(IPayrollRepository payrollRepository)
        {
            _payrollRepository = payrollRepository;
        }

        // 1. Run monthly payroll
        public async Task<long> RunPayrollAsync(int month, int year)
        {
            if (month < 1 || month > 12)
            {
                throw new ArgumentException(
                    "Month must be between 1 and 12.");
            }

            if (year < 2000 || year > 9999)
            {
                throw new ArgumentException(
                    "Year must be between 2000 and 9999.");
            }

            return await _payrollRepository.RunPayrollAsync(month, year);
        }

        // 2. Get payroll by month and year
        public async Task<PayrollRunResponseDto?> GetPayrollByMonthYearAsync(
            int month,
            int year,
            int pageNumber, 
            int pageSize)
        {
            if (month < 1 || month > 12)
            {
                throw new ArgumentException(
                    "Month must be between 1 and 12.");
            }

            if (year < 2000 || year > 9999)
            {
                throw new ArgumentException(
                    "Year must be between 2000 and 9999.");
            }

            if (pageNumber < 1)
                throw new ArgumentException(
                    "Page number must be greater than zero.");

            if (pageSize < 1 || pageSize > 100)
                throw new ArgumentException(
                    "Page size must be between 1 and 100.");

            return await _payrollRepository.GetPayrollByMonthYearAsync(
                month,
                year,
                pageNumber,
                pageSize);
        }

        // 3. Get employee payslip
        public async Task<PayslipResponseDto?> GetPayslipAsync(
            long runId,
            long employeeId)
        {
            if (runId <= 0)
            {
                throw new ArgumentException(
                    "Run ID must be greater than zero.");
            }

            if (employeeId <= 0)
            {
                throw new ArgumentException(
                    "Employee ID must be greater than zero.");
            }

            return await _payrollRepository.GetPayslipAsync(
                runId,
                employeeId);
        }
    }
}
