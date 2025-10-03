namespace EmployeeApp.Application.Interfaces.Repositories;

public interface IDepartmentRepository
{
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);
}