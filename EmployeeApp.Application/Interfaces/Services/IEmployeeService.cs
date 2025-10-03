using EmployeeApp.Application.Dtos.Employees;
using EmployeeApp.Application.Models;
using EmployeeApp.Domain;

namespace EmployeeApp.Application.Interfaces.Services;

public interface IEmployeeService
{
    Task<int> CreateEmployeeAsync(CreateEmployeeDto employee, CancellationToken cancellationToken);
    Task<bool> DeleteEmployeeAsync(int employeeId, CancellationToken cancellationToken);
    Task<List<EmployeeResponseDto>> GetAllByCompanyIdAsync(int companyId, PaginationParams pagination, CancellationToken cancellationToken);
    Task<List<EmployeeResponseDto>> GetAllByDepartmentIdAsync(int departmentId, PaginationParams pagination, CancellationToken cancellationToken);
    Task<bool> UpdateEmployeeAsync(int employeeId ,UpdateEmployeeDto employee, CancellationToken cancellationToken);
}