using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Tests.Domain;

public class EmployeeTests
{
    [TestCase(EmployeeRole.Zookeeper, EmployeeOperation.Feed, true)]
    [TestCase(EmployeeRole.Zookeeper, EmployeeOperation.Treat, false)]
    [TestCase(EmployeeRole.Veterinarian, EmployeeOperation.Feed, false)]
    [TestCase(EmployeeRole.Veterinarian, EmployeeOperation.Treat, true)]
    [TestCase(EmployeeRole.Guide, EmployeeOperation.Feed, false)]
    [TestCase(EmployeeRole.Guide, EmployeeOperation.Treat, false)]
    [TestCase(EmployeeRole.Maintenance, EmployeeOperation.Feed, false)]
    [TestCase(EmployeeRole.Maintenance, EmployeeOperation.Treat, false)]
    public void CanPerform_RoleAndOperation_ReturnsExpectedPermission(
        EmployeeRole role, EmployeeOperation operation, bool expected)
    {
        var employee = new Employee(1, "Иван", role, true);

        Assert.That(employee.CanPerform(operation), Is.EqualTo(expected));
    }

    [Test]
    public void CanPerform_UnknownOperation_ReturnsFalse()
    {
        var employee = new Employee(1, "Иван", EmployeeRole.Zookeeper, true);

        Assert.That(employee.CanPerform((EmployeeOperation)(-1)), Is.False);
    }
}
