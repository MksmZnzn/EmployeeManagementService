namespace EmployeeApp.Application.Dtos.Employees;

public class UpdateEmployeeDto
{
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public string? Phone { get; set; }
    public PassportDto? Passport { get; set; }
    public DepartmentDto? Department { get; set; }
}