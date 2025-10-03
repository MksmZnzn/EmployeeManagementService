namespace EmployeeApp.Persistence.Constants;

public static class SqlCommandsConstants
{
    #region Employees

    public const string InsertEmployee = @"INSERT INTO employees (name, surname, phone, company_id, department_id)
                                            VALUES (@Name, @Surname, @Phone, @CompanyId, @DepartmentId)
                                            RETURNING id;";
    
    public const string UpdateEmployee = @"UPDATE employees 
                                            SET 
                                                name = COALESCE(@Name, name),
                                                surname = COALESCE(@Surname, surname),
                                                phone = COALESCE(@Phone, phone),
                                                company_id = COALESCE(@CompanyId, company_id)
                                            WHERE id = @id;";
    
    public const string DeleteEmployee = @"DELETE FROM employees WHERE id = @id;";
    
    public const string GetEmployeeById = @"SELECT
                                                e.id as Id,
                                                e.name as Name,
                                                e.surname as Surname,
                                                e.phone as Phone,
                                                e.company_id as CompanyId,
                                                e.department_id as DepartmentId,

                                                d.id as Id,
                                                d.name as Name,
                                                d.phone as Phone,
                                                d.company_id as CompanyId,

                                                p.id as Id,
                                                p.type as Type,
                                                p.number as Number,
                                                p.employee_id as EmployeeId
                                            FROM employees e
                                            LEFT JOIN departments d ON d.id = e.department_id
                                            LEFT JOIN passports p ON p.employee_id = e.id
                                            WHERE e.id = @id;";
    
    public const string GetAllEmployeesByCompanyId = @"SELECT
                                                        e.id as Id,
                                                        e.name as Name,
                                                        e.surname as Surname,
                                                        e.phone as Phone,
                                                        e.company_id as CompanyId,
                                                        e.department_id as DepartmentId,

                                                        d.id as Id,
                                                        d.name as Name,
                                                        d.phone as Phone,
                                                        d.company_id as CompanyId,

                                                        p.id as Id,
                                                        p.type as Type,
                                                        p.number as Number,
                                                        p.employee_id as EmployeeId
                                                    FROM employees e
                                                    LEFT JOIN departments d ON d.id = e.department_id
                                                    LEFT JOIN passports p ON p.employee_id = e.id
                                                    WHERE e.company_id = @company_id
                                                    ORDER BY e.id
                                                    LIMIT @PageSize OFFSET @Offset;";
    
    public const string GetAllEmployeesByDepartmentId = @"SELECT
                                                            e.id as Id,
                                                            e.name as Name,
                                                            e.surname as Surname,
                                                            e.phone as Phone,
                                                            e.company_id as CompanyId,
                                                            e.department_id as DepartmentId,

                                                            d.id as Id,
                                                            d.name as Name,
                                                            d.phone as Phone,
                                                            d.company_id as CompanyId,

                                                            p.id as Id,
                                                            p.type as Type,
                                                            p.number as Number,
                                                            p.employee_id as EmployeeId
                                                        FROM employees e
                                                        LEFT JOIN departments d ON d.id = e.department_id
                                                        LEFT JOIN passports p ON p.employee_id = e.id
                                                        WHERE e.department_id = @department_id
                                                        ORDER BY e.id
                                                        LIMIT @PageSize OFFSET @Offset;";
    #endregion

    #region Departments

    public const string ExistDepartment = @"SELECT COUNT(1) FROM departments WHERE id = @Id;";

    #endregion

    #region Passports
    public const string InsertPassport = @"INSERT INTO passports (type, number, employee_id)
                                            VALUES (@Type, @Number, @EmployeeId)
                                            RETURNING id;";
    
    public const string DeletePassport = @"DELETE FROM passports WHERE id = @id;";
    
    public const string UpdatePassport = @"UPDATE passports 
                                            SET 
                                                type = COALESCE(@Type, type),
                                                number = COALESCE(@Number, number)
                                            WHERE employee_id = @EmployeeId
                                            RETURNING id;";

    #endregion
}