using Dapper;
using Payroll.Api.Data;
using Payroll.Api.Models.DTOs.Responses;
using Payroll.Api.Repositories.Interfaces;

namespace Payroll.Api.Repositories.Implementations
{
    public class PayrollRepository : IPayrollRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public PayrollRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // 1. Execute monthly payroll
        public async Task<long> RunPayrollAsync(int month, int year)
        {
            const string sql = """
            CALL public.usp_run_payroll(@Month, @Year);
            """;

            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            await connection.ExecuteAsync(sql, new
            {
                Month = month,
                Year = year
            });

            // Retrieve the generated RunId after successful execution.
            const string runIdSql = """
            SELECT run_id
            FROM payroll_runs
            WHERE payroll_month = @Month
              AND payroll_year = @Year;
            """;

            var runId = await connection.QuerySingleAsync<long>(
                runIdSql,
                new { Month = month, Year = year });

            return runId;
        }

        // 2. Get payroll by month and year
        public async Task<PayrollRunResponseDto?> GetPayrollByMonthYearAsync(
            int month,
            int year,
            int pageNumber,
            int pageSize)
        {
            const string sql = """
            SELECT
                pr.run_id AS "RunId",
                pr.payroll_month AS "Month",
                pr.payroll_year AS "Year",
                pr.status AS "Status",
                pr.created_at AS "CreatedAt",
                pr.finalized_at AS "FinalizedAt"
            FROM payroll_runs pr
            WHERE pr.payroll_month = @Month
              AND pr.payroll_year = @Year;
            """;

            await using var connection = _connectionFactory.CreateConnection();

            var payrollRun = await connection.QuerySingleOrDefaultAsync<PayrollRunResponseDto>(
                sql,
                new { Month = month, Year = year });

            if (payrollRun is null)
            {
                return null;
            }

            const string countSql = """
            SELECT COUNT(*)
            FROM payroll_details
            WHERE run_id = @RunId;
            """;

            var totalRecords = await connection.QuerySingleAsync<int>(
                countSql,
                new { payrollRun.RunId });

            var offset = (long)(pageNumber - 1) * pageSize;

            const string detailsSql = """
            SELECT
                employee_id AS "EmployeeId",
                employee_name AS "EmployeeName",
                basic_salary AS "BasicSalary",
                working_days AS "WorkingDays",
                days_present AS "DaysPresent",
                gross_pay AS "GrossPay",
                pf_deduction AS "PfDeduction",
                professional_tax AS "ProfessionalTax",
                net_pay AS "NetPay"
            FROM payroll_details
            WHERE run_id = @RunId
            ORDER BY employee_id
            LIMIT @PageSize
            OFFSET @Offset;
            """;

            var employees = await connection.QueryAsync<PayrollDetailResponseDto>(
                detailsSql,
                new { payrollRun.RunId,
                PageSize = pageSize,
                Offset = offset
                });

            var totalPages = (int)Math.Ceiling(
                (double)totalRecords / pageSize);

            payrollRun.Employees = new PagedResponseDto<PayrollDetailResponseDto>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                Data = employees
            };

            return payrollRun;
        }

        // 3. Get individual employee payslip
        public async Task<PayslipResponseDto?> GetPayslipAsync(
            long runId,
            long employeeId)
        {
            const string sql = """
            SELECT
                pd.run_id AS "RunId",
                pr.payroll_month AS "Month",
                pr.payroll_year AS "Year",
                e.employee_code AS "EmployeeCode",
                pd.employee_name AS "EmployeeName",
                d.department_name AS "DepartmentName",
                pd.basic_salary AS "BasicSalary",
                pd.working_days AS "WorkingDays",
                pd.days_present AS "DaysPresent",
                pd.gross_pay AS "GrossPay",
                pd.pf_deduction AS "PfDeduction",
                pd.professional_tax AS "ProfessionalTax",
                pd.net_pay AS "NetPay",
                pr.finalized_at AS "FinalizedAt"
            FROM payroll_details pd
            INNER JOIN payroll_runs pr
                ON pd.run_id = pr.run_id
            INNER JOIN employees e
                ON pd.employee_id = e.employee_id
            INNER JOIN departments d
                ON e.department_id = d.department_id
            WHERE pd.run_id = @RunId
              AND pd.employee_id = @EmployeeId;
            """;

            await using var connection = _connectionFactory.CreateConnection();

            var payslip = await connection.QuerySingleOrDefaultAsync<PayslipResponseDto>(
                sql,
                new
                {
                    RunId = runId,
                    EmployeeId = employeeId
                });

            return payslip;
        }
    }
}
