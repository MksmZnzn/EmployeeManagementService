using EmployeeApp.Application.Dtos.Employees;
using EmployeeApp.Application.Interfaces.Services;
using EmployeeApp.Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApp.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;
    private readonly ILogger<EmployeesController> _logger;

    public EmployeesController(IEmployeeService employeeService,
        ILogger<EmployeesController> logger)
    {
        _employeeService = employeeService;
        _logger = logger;
    }

    // GET api/Employees/company/1?page=1&pageSize=10
    [HttpGet("company/{companyId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK,  Type = typeof(List<EmployeeResponseDto>))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<EmployeeResponseDto>>> GetByCompany(
        int companyId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var pagination = new PaginationParams { Page = page, PageSize = pageSize };
        var employees = await _employeeService
            .GetAllByCompanyIdAsync(companyId, pagination, cancellationToken);
        if (employees.Count == 0)
            return NotFound();
        return Ok(employees);
    }

    // GET /api/Employees/department/1?page=1&pageSize=10
    [HttpGet("department/{departmentId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK,  Type = typeof(List<EmployeeResponseDto>))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<EmployeeResponseDto>>> GetByDepartment(
        int departmentId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var pagination = new PaginationParams { Page = page, PageSize = pageSize };
        var employees = await _employeeService.GetAllByDepartmentIdAsync(departmentId, pagination, cancellationToken);
        if (employees.Count == 0)
            return NotFound();
        return Ok(employees);
    }
    
    // POST /api/Employees
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(int))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<int>> Create(CreateEmployeeDto dto, CancellationToken ct)
    {
        try
        {
            var id = await _employeeService.CreateEmployeeAsync(dto, ct);
            return Ok(id);
        }
        catch (Exception e)
        {
            _logger.LogError(e.Message, "Ошибка при создании сотрудника");
            return BadRequest();
        }
    }

    // PATCH /api/Employees/update/12
    [HttpPatch("update/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, UpdateEmployeeDto dto, CancellationToken cancellationToken)
    {
        var updated = await _employeeService.UpdateEmployeeAsync(id, dto, cancellationToken);
        if(!updated) return NotFound();
        return NoContent();
    }

    // DELETE /api/Employees/delete/12
    [HttpDelete("delete/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _employeeService.DeleteEmployeeAsync(id, cancellationToken);
        if(!deleted) return NotFound();
        return NoContent();
    }
}