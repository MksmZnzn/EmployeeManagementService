using System.ComponentModel.DataAnnotations;

namespace EmployeeApp.Application.Dtos.Employees;

public class CreateEmployeeDto
{
    [Required]
    public string? Name { get; set; }
    [Required]
    public string? Surname { get; set; }
    public string? Phone { get; set; }
    [Required]
    public int CompanyId { get; set; }
    public int DepartmentId { get; set; }
    [Required]
    public PassportDto? Passport { get; set; }
}