using Moq;
using NUnit.Framework;
using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Services;
using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Tests;

public class ChangeEmployeeRoleServiceTests
{
    private Mock<IEmployeeRepository> employees = null!;
    private ChangeEmployeeRoleService sut = null!;

    [SetUp]
    public void SetUp()
    {
        employees = new Mock<IEmployeeRepository>();
        sut = new ChangeEmployeeRoleService(employees.Object);
    }

    private static Employee NewEmployee(int id = 1, EmployeeRole role = EmployeeRole.Guide) =>
        new(id, "Пётр", role, isAvailable: true);

    private void VerifyNoChanges()
    {
        employees.Verify(r => r.UpdateAsync(It.IsAny<Employee>()), Times.Never);
        employees.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task Execute_NullRequest_ReturnsValidationError()
    {
        var result = await sut.ExecuteAsync(null!);

        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.ValidationError));
        Assert.That(result.Error.Code, Is.EqualTo("Employee.NullRequest"));
        VerifyNoChanges();
    }

    [TestCase(0)]
    [TestCase(-1)]
    public async Task Execute_InvalidEmployeeId_ReturnsValidationError(int employeeId)
    {
        var request = new ChangeEmployeeRoleRequest { EmployeeId = employeeId, NewRole = EmployeeRole.Zookeeper };

        var result = await sut.ExecuteAsync(request);

        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.ValidationError));
        Assert.That(result.Error.Code, Is.EqualTo("Employee.InvalidId"));
        VerifyNoChanges();
    }

    [Test]
    public async Task Execute_EmployeeNotFound_ReturnsNotFound()
    {
        employees.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Employee?)null);

        var result = await sut.ExecuteAsync(new ChangeEmployeeRoleRequest
        {
            EmployeeId = 1,
            NewRole = EmployeeRole.Zookeeper
        });

        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
        Assert.That(result.Error.Code, Is.EqualTo("Employee.NotFound"));
        VerifyNoChanges();
    }

    [Test]
    public async Task Execute_InvalidRole_ReturnsValidationError_AndDoesNotSave()
    {
        var employee = NewEmployee(role: EmployeeRole.Guide);
        employees.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(employee);

        var result = await sut.ExecuteAsync(new ChangeEmployeeRoleRequest
        {
            EmployeeId = 1,
            NewRole = (EmployeeRole)999
        });

        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.ValidationError));
        Assert.That(result.Error.Code, Is.EqualTo("Employee.InvalidRole"));
        Assert.That(employee.RoleName, Is.EqualTo(EmployeeRole.Guide));
        VerifyNoChanges();
    }

    [Test]
    public async Task Execute_ValidRole_ChangesAndSaves()
    {
        var employee = NewEmployee(id: 1, role: EmployeeRole.Guide);
        employees.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(employee);

        var result = await sut.ExecuteAsync(new ChangeEmployeeRoleRequest
        {
            EmployeeId = 1,
            NewRole = EmployeeRole.Zookeeper
        });

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(employee.RoleName, Is.EqualTo(EmployeeRole.Zookeeper));
        Assert.That(result.Value!.RoleName, Is.EqualTo(EmployeeRole.Zookeeper));
        employees.Verify(r => r.UpdateAsync(employee), Times.Once);
        employees.Verify(r => r.SaveChangesAsync(), Times.Once);
    }
}
