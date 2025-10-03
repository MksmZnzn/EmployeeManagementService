using System.Data;
using Dapper;
using EmployeeApp.Application.Interfaces.Repositories;
using EmployeeApp.Persistence.Constants;

namespace EmployeeApp.Persistence.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly IDbConnection _db;
    
    public DepartmentRepository(IDbConnection db)
    {
        _db = db;
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
    {
        var count = await _db.ExecuteScalarAsync<int>(SqlCommandsConstants.ExistDepartment, new { Id = id });
        return count > 0;
    }
}