using Dapper;
using Microsoft.AspNetCore.Connections;
using Payroll.Api.Data;
using Payroll.Api.Models.DTOs.Responses;
using Payroll.Api.Repositories.Interfaces;

namespace Payroll.Api.Repositories.Implementations
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;
        public EmployeeRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        public async Task<IEnumerable<EmployeeResponseDto>> GetAllEmployeesAsync()
        {
            const string sql = """
            SELECT
                e.employee_id AS "EmployeeId",
                e.employee_code AS "EmployeeCode",
                e.first_name AS "FirstName",
                e.last_name AS "LastName",
                d.department_name AS "DepartmentName",
                e.basic_salary AS "BasicSalary",
                e.is_active AS "IsActive",
                e.hire_date AS "HireDate"
            FROM employees e
            INNER JOIN departments d
                ON e.department_id = d.department_id
            ORDER BY e.employee_id;
            """;

            await using var connection = _connectionFactory.CreateConnection();

            var employees = await connection.QueryAsync<EmployeeResponseDto>(sql);

            return employees;
        }
    }
}
