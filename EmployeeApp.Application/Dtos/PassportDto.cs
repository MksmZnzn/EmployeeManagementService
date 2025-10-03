using System.ComponentModel.DataAnnotations;

namespace EmployeeApp.Application.Dtos;

public class PassportDto
{
    [Required]
    public string Type { get; set; }
    [Required]
    public string Number { get; set; }
}