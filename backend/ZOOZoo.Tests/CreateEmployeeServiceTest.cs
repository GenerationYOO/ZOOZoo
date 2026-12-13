using Moq;
using NUnit.Framework;
using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Services;
using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Tests;

public class CreateEmployeeServiceTest
{
    private Mock<IEmployeeRepository> employeesRepositoryMock = null!;
    private CreateEmployeeService sut = null!;

    [SetUp]
    public void SetUp()
    {
        employeesRepositoryMock = new Mock<IEmployeeRepository>();
        sut = new CreateEmployeeService(employeesRepositoryMock.Object);
    }

    private static CreateEmployeeRequest ValidRequest() => new()
    {
        Name = "Иван Иванов",
        RoleName = EmployeeRole.Zookeeper,
        IsAvailable = true
    };

    [Test]
    public async Task CreateEmployeeAsync_ValidRequest_AddsEmployeeAndSavesChanges()
    {
        var request = ValidRequest();

        var result = await sut.CreateEmployeeAsync(request);

        Assert.That(result.IsSuccess, Is.True);
        var addedEmployee = employeesRepositoryMock.Invocations
            .Single(invocation => invocation.Method.Name == nameof(IEmployeeRepository.AddAsync))
            .Arguments[0] as Employee;
        Assert.That(addedEmployee, Is.Not.Null);
        Assert.That(addedEmployee!.Name, Is.EqualTo(request.Name));
        Assert.That(addedEmployee.RoleName, Is.EqualTo(request.RoleName));
        Assert.That(addedEmployee.IsAvailable, Is.EqualTo(request.IsAvailable));
        employeesRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Employee>()), Times.Once);
        employeesRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task CreateEmployeeAsync_EmptyName_ReturnsValidationErrorAndDoesNotSave()
    {
        var request = ValidRequest() with { Name = "   " };

        var result = await sut.CreateEmployeeAsync(request);

        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.ValidationError));
        Assert.That(result.Error.Code, Is.EqualTo("Employee.EmptyName"));
        employeesRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Employee>()), Times.Never);
        employeesRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task CreateEmployeeAsync_UnknownRole_ReturnsValidationErrorAndDoesNotSave()
    {
        var request = ValidRequest() with { RoleName = (EmployeeRole)999 };

        var result = await sut.CreateEmployeeAsync(request);

        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.ValidationError));
        Assert.That(result.Error.Code, Is.EqualTo("Employee.InvalidRole"));
        employeesRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Employee>()), Times.Never);
        employeesRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }
}
