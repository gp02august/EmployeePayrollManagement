using Payroll.Api.Models.DTOs.Responses;
namespace Payroll.Api.Repositories.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<EmployeeResponseDto>> GetAllEmployeesAsync();
    }
}
