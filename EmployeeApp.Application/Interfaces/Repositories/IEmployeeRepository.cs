using EmployeeApp.Application.Models;
using EmployeeApp.Domain;

namespace EmployeeApp.Application.Interfaces.Repositories;

public interface IEmployeeRepository
{
    Task<int> AddAsync(Employee employee, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
    Task<List<Employee>> GetAllByCompanyIdAsync(int companyId, PaginationParams pagination, CancellationToken cancellationToken);
    Task<List<Employee>> GetAllByDepartmentIdAsync(int departmentId, PaginationParams pagination, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Employee employee, CancellationToken cancellationToken);
    Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken);
}