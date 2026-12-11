using Payroll.Api.Models.DTOs.Responses;

namespace Payroll.Api.Services.Interfaces
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeResponseDto>> GetAllEmployeesAsync();
    }
}
