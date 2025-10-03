using AutoMapper;
using EmployeeApp.Application.Dtos.Employees;
using EmployeeApp.Application.Interfaces.Repositories;
using EmployeeApp.Domain;
using EmployeeApp.Persistence.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace EmployeeServiceTest.Unit;

public class EmployeeServiceTest
{
    private readonly Mock<IEmployeeRepository> _employeeRepoMock;
    private readonly Mock<IDepartmentRepository> _departmentRepoMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly EmployeeService _employeeService;

    public EmployeeServiceTest()
    {
        _employeeRepoMock = new Mock<IEmployeeRepository>();
        _departmentRepoMock = new Mock<IDepartmentRepository>();
        _mapperMock = new Mock<IMapper>();
        var loggerMock = new Mock<ILogger<EmployeeService>>();

        _employeeService = new EmployeeService(
            _employeeRepoMock.Object,
            loggerMock.Object,
            _mapperMock.Object,
            _departmentRepoMock.Object
        );
    }

    [Fact]
    public async Task CreateEmployeeAsync_ShouldReturnThrow_WhenCompanyIdInvalid()
    {
        // arrange
        var dto = new CreateEmployeeDto(){CompanyId = 0, Name = "Test", Surname = "User"};
        // act
        var act = async () => await _employeeService.CreateEmployeeAsync(dto, It.IsAny<CancellationToken>());
        // assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("*Company ID*");
    }

    [Fact]
    public async Task CreateEmployeeAsync_ShouldReturnThrow_WhenDepartmentDoesNotExist()
    {
        // arrange
        var dto = new CreateEmployeeDto()
        {
            CompanyId = 1,
            Name = "Test",
            Surname = "User",
            DepartmentId = 99
        };
        _departmentRepoMock.Setup(d =>
                d.ExistsAsync(dto.DepartmentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        // act
        var act = async () => await _employeeService
            .CreateEmployeeAsync(dto, It.IsAny<CancellationToken>());
        // assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("*Department*");
    }

    [Fact]
    public async Task CreateEmployeeAsync_ShouldReturnEmployeeId_WhenModelValid()
    {
        // arrange
        var dto = new CreateEmployeeDto()
        {
            CompanyId = 1,
            Name = "Test",
            Surname = "User",
            DepartmentId = 1
        };
        _departmentRepoMock.Setup( d => 
            d.ExistsAsync(dto.DepartmentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        var employee = new Employee() { Id = 1 };
        _mapperMock.Setup( m => m.Map<Employee>(dto)).Returns(employee);
        _employeeRepoMock.Setup(e =>
                e.AddAsync(employee, It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        // act
        var id =  await _employeeService.CreateEmployeeAsync(dto, It.IsAny<CancellationToken>());
        // assert
        id.Should().Be(1);
    }

    [Fact]
    public async Task UpdateEmployeeAsync_ShouldReturnFalse_WhenNotFound()
    {
        // arrange
        _employeeRepoMock.Setup(e => 
            e.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);
        // act
        var act = await _employeeService.UpdateEmployeeAsync(1, new UpdateEmployeeDto(), It.IsAny<CancellationToken>());
        // assert
        act.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteEmployeeAsync_ShouldReturnTrue_WhenDeleted()
    {
        // arrange
        _employeeRepoMock.Setup( e => 
            e.DeleteAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        // act
        var act = await _employeeService.DeleteEmployeeAsync(1, It.IsAny<CancellationToken>());
        //assert
        act.Should().BeTrue();
    }
}