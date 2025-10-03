using System.Data;
using EmployeeApp.Application.Interfaces.Repositories;
using EmployeeApp.Application.Models;
using Dapper;
using EmployeeApp.Persistence.Constants;
using EmployeeApp.Domain;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly IDbConnection _db;
    
    public EmployeeRepository(IDbConnection db)
    {
        _db = db;
    }

    public async Task<int> AddAsync(Employee employee, CancellationToken cancellationToken)
    {
        using var transaction = _db.BeginTransaction();

        try
        {
            var employeeId = await _db.ExecuteScalarAsync<int>(
                SqlCommandsConstants.InsertEmployee,
                new
                {
                    employee.Name,
                    employee.Surname,
                    employee.Phone,
                    employee.CompanyId,
                    employee.DepartmentId
                },
                transaction);

            employee.Id = employeeId;
            
            if (employee.Passport != null)
            {
                await _db.ExecuteScalarAsync<int>(
                    SqlCommandsConstants.InsertPassport,
                    new
                    {
                        employee.Passport.Type,
                        employee.Passport.Number,
                        EmployeeId = employeeId
                    },
                    transaction);
            }

            transaction.Commit();
            return employeeId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        using var transaction = _db.BeginTransaction();
        try
        {
            await _db.ExecuteAsync(SqlCommandsConstants.DeletePassport, new { Id = id }, transaction);
            
            var affected = await _db.ExecuteAsync(SqlCommandsConstants.DeleteEmployee, new { Id = id }, transaction);

            transaction.Commit();
            return affected > 0;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<bool> UpdateAsync(Employee employee, CancellationToken cancellationToken)
    {
        using var transaction = _db.BeginTransaction();
        try
        {
            var empAffected = await _db.ExecuteAsync(SqlCommandsConstants.UpdateEmployee, new
            {
                employee.Name,
                employee.Surname,
                employee.Phone,
                employee.CompanyId,
                employee.DepartmentId,
                employee.Id,
            }, transaction); 
            
            await _db.ExecuteAsync(SqlCommandsConstants.UpdatePassport, new
            {
                employee.Passport.Type,
                employee.Passport.Number,
                EmployeeId = employee.Id
            }, transaction);

            transaction.Commit();
            return empAffected > 0;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<List<Employee>> GetAllByCompanyIdAsync(int companyId, PaginationParams pagination, CancellationToken cancellationToken)
    {
        var parameters = new { 
            company_id = companyId,
            PageSize = pagination.PageSize,
            Offset = pagination.Offset
        };
        
        var employees = await _db.QueryAsync<Employee, Department, Passport, Employee>(
            SqlCommandsConstants.GetAllEmployeesByCompanyId,
            (employee, department, passport) =>
            {
                employee.Department = department;
                employee.Passport = passport;
                return employee;
            },
            parameters,
            splitOn: "Id,Id"
        );
        
        return employees.ToList();
    }

    public async Task<List<Employee>> GetAllByDepartmentIdAsync(int departmentId, PaginationParams pagination, CancellationToken cancellationToken)
    {
        var parameters = new { 
            department_id = departmentId,
            PageSize = pagination.PageSize,
            Offset = pagination.Offset
        };
        
        var employees = await _db.QueryAsync<Employee, Department, Passport, Employee>(
            SqlCommandsConstants.GetAllEmployeesByDepartmentId,
            (employee, department, passport) =>
            {
                employee.Department = department;
                employee.Passport = passport;
                return employee;
            },
            parameters,
            splitOn: "Id,Id"
        );
        
        return employees.ToList();
    }
    
    public async Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var result = await _db.QueryAsync<Employee, Department, Passport, Employee>(
            SqlCommandsConstants.GetEmployeeById,
            (employee, department, passport) =>
            {
                employee.Department = department;
                employee.Passport = passport;
                return employee;
            },
            new { Id = id },
            splitOn: "id,id"
        );
        
        return result.FirstOrDefault();
    }
}