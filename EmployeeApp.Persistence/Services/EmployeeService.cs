using AutoMapper;
using EmployeeApp.Application.Dtos.Employees;
using EmployeeApp.Application.Interfaces.Repositories;
using EmployeeApp.Application.Interfaces.Services;
using EmployeeApp.Application.Models;
using Microsoft.Extensions.Logging;
using EmployeeApp.Domain;

namespace EmployeeApp.Persistence.Services;

/// <summary>
/// Сервис контроля сотрудников
/// </summary>
public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private ILogger<EmployeeService> _logger;
    private readonly IMapper _mapper;

    public EmployeeService(IEmployeeRepository employeeRepository, 
        ILogger<EmployeeService> logger,
        IMapper mapper, 
        IDepartmentRepository departmentRepository)
    {
        _employeeRepository = employeeRepository;
        _logger = logger;
        _mapper = mapper;
        _departmentRepository = departmentRepository;
    }

    /// <summary>
    /// Создание сотрудника
    /// </summary>
    /// <param name="dto">Модель создания сотрудника</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Id сотрудника</returns>
    public async Task<int> CreateEmployeeAsync(CreateEmployeeDto dto, CancellationToken cancellationToken)
    {
        if (dto.CompanyId <= 0)
        {
            _logger.LogWarning("Попытка создать сотрудника с некорректным CompanyId={CompanyId}", dto.CompanyId);
            throw new ArgumentException("Company ID must be greater than 0", nameof(dto.CompanyId));
        }

        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            _logger.LogWarning("Попытка создать сотрудника без имени");
            throw new ArgumentException("Employee name is required", nameof(dto.Name));
        }

        if (string.IsNullOrWhiteSpace(dto.Surname))
        {
            _logger.LogWarning("Попытка создать сотрудника без фамилии");
            throw new ArgumentException("Employee surname is required", nameof(dto.Surname));
        }
        
        var departmentExists = await _departmentRepository.ExistsAsync(dto.DepartmentId, cancellationToken);
        if (!departmentExists)
        {
            _logger.LogWarning("Попытка создать сотрудника с несуществующим департаментом {DepartmentId}", dto.DepartmentId);
            throw new ArgumentException($"Department with ID {dto.DepartmentId} not found");
        }
        
        var employee = _mapper.Map<Employee>(dto);

        var employeeId = await _employeeRepository.AddAsync(employee, cancellationToken);

        _logger.LogInformation("Создан новый сотрудник Id={EmployeeId}, Name={Name} {Surname}", employeeId, dto.Name, dto.Surname);
        
        return employeeId;
    }

    /// <summary>
    /// Удаление сотрудника
    /// </summary>
    /// <param name="employeeId">Id сотрудника</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns></returns>
    public async Task<bool> DeleteEmployeeAsync(int employeeId, CancellationToken cancellationToken)
    {
        var result = await _employeeRepository.DeleteAsync(employeeId, cancellationToken);
        if(result)
            _logger.LogInformation("Сотрудник Id={employeeId} был удален", employeeId);
        else
            _logger.LogWarning("Попытка удалить несуществующего сотрудника Id={employeeId}", employeeId);
        return result;
    }

    /// <summary>
    /// Получить список сотрудников по Id компании
    /// </summary>
    /// <param name="companyId">Id компании</param>
    /// <param name="pagination">Пагинация</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns></returns>
    public async Task<List<EmployeeResponseDto>> GetAllByCompanyIdAsync(int companyId,
        PaginationParams pagination, CancellationToken cancellationToken)
    {
        var employees = await _employeeRepository.GetAllByCompanyIdAsync(companyId, pagination, cancellationToken);
        return _mapper.Map<List<EmployeeResponseDto>>(employees);
    }

    /// <summary>
    /// Получить список сотрудников по Id отдела
    /// </summary>
    /// <param name="departmentId">Id отдела</param>
    /// <param name="pagination">Пагинация</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns></returns>
    public async Task<List<EmployeeResponseDto>> GetAllByDepartmentIdAsync(int departmentId,
        PaginationParams pagination, CancellationToken cancellationToken)
    {
        var employees = await _employeeRepository.GetAllByDepartmentIdAsync(departmentId, pagination, cancellationToken);
        return _mapper.Map<List<EmployeeResponseDto>>(employees);
    }

    /// <summary>
    /// Обновление сотрудников
    /// </summary>
    /// <param name="employeeId">Id сотрудников</param>
    /// <param name="dto">Модель сотрудника</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns></returns>
    public async Task<bool> UpdateEmployeeAsync(int employeeId, UpdateEmployeeDto dto, CancellationToken cancellationToken)
    {
        var existing = await _employeeRepository.GetByIdAsync(employeeId, cancellationToken);
        if (existing == null)
        {
            _logger.LogWarning("Попытка обновить несуществующего сотрудника Id={EmployeeId}", employeeId);
            return false;
        }
        
        _mapper.Map(dto, existing);
        
        var result = await _employeeRepository.UpdateAsync(existing, cancellationToken);
        if (result)
            _logger.LogInformation("Сотрудник Id={EmployeeId} обновлён", employeeId);
        else
            _logger.LogError("Ошибка при обновлении сотрудника Id={EmployeeId}", employeeId);
        
        return result;
    }
}