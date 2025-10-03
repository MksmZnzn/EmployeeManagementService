namespace EmployeeApp.Application.Dtos.Employees;

public class EmployeeResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Phone { get; set; }
    public int CompanyId { get; set; }
    public PassportDto Passport { get; set; }
    public DepartmentDto Department { get; set; }
}