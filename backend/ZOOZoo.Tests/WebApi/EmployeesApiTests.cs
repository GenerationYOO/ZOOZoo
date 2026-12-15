using System.Net;
using System.Net.Http.Json;
using Moq;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Tests.WebApi;

public class EmployeesApiTests : ApiTestBase
{
    [Test]
    public async Task Create_ValidBody_ReturnsCreatedAndMapsEmployee()
    {
        var body = new { name = "Пётр", roleName = EmployeeRole.Guide, isAvailable = false };

        using var response = await Client.PostAsJsonAsync("employees", body);

        var json = await ReadJson(response, HttpStatusCode.Created);
        Assert.That(json.GetProperty("id").TryGetInt32(out _), Is.True);
        Api.Employees.Verify(r => r.AddAsync(It.Is<Employee>(e =>
            e.Name == body.name && e.RoleName == EmployeeRole.Guide && !e.IsAvailable)), Times.Once);
    }

    [Test]
    public async Task Create_UnknownRole_ReturnsBadRequest()
    {
        var body = new { name = "Пётр", roleName = 999, isAvailable = true };

        using var response = await Client.PostAsJsonAsync("employees", body);

        await AssertError(response, HttpStatusCode.BadRequest, ErrorType.ValidationError, "Employee.InvalidRole");
        Api.Employees.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task ChangeRole_ValidRequest_ReturnsUpdatedRole()
    {
        var employee = new Employee(7, "Пётр", EmployeeRole.Guide, true);
        Api.Employees.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(employee);

        using var response = await Client.PatchAsJsonAsync("employees/7/role", new { newRole = EmployeeRole.Veterinarian });

        var json = await ReadJson(response, HttpStatusCode.OK);
        Assert.That(json.GetProperty("employeeId").GetInt32(), Is.EqualTo(7));
        Assert.That(json.GetProperty("roleName").GetInt32(), Is.EqualTo((int)EmployeeRole.Veterinarian));
        Assert.That(employee.RoleName, Is.EqualTo(EmployeeRole.Veterinarian));
    }

    [Test]
    public async Task ChangeRole_MissingEmployee_ReturnsNotFound()
    {
        using var response = await Client.PatchAsJsonAsync("employees/99/role", new { newRole = EmployeeRole.Guide });

        await AssertError(response, HttpStatusCode.NotFound, ErrorType.NotFound, "Employee.NotFound");
    }
}
