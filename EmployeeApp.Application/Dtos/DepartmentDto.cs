using System.ComponentModel.DataAnnotations;

namespace EmployeeApp.Application.Dtos;

public class DepartmentDto
{
    [Required]
    public string Name { get; set; }
    public string Phone { get; set; }
}