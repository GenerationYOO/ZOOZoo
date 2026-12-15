using System.Net;
using System.Net.Http.Json;
using Moq;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Domain.Domain.Entities;
using ZOOZoo.Domain.Domain.Enums;
using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Tests.WebApi;

public class FeedingApiTests : ApiTestBase
{
    [SetUp]
    public void SetupFeeding()
    {
        Api.Animals.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(NewAnimal());
        Api.Employees.Setup(r => r.GetByIdAsync(7))
            .ReturnsAsync(new Employee(7, "Пётр", EmployeeRole.Zookeeper, true));
        Api.Foods.Setup(r => r.GetByIdAsync(6))
            .ReturnsAsync(Food.Create(6, "Мясо", FoodCategory.Meat, FoodUnit.Kilogram));
    }

    [Test]
    public async Task Feed_ValidRequest_ReturnsSubmittedFeedingTime()
    {
        var body = new { animalId = 1, employeeId = 7, foodId = 6, currentTime = Now.AddMinutes(15) };

        using var response = await Client.PostAsJsonAsync("feeding", body);

        var json = await ReadJson(response, HttpStatusCode.OK);
        Assert.That(json.GetProperty("animalId").GetInt32(), Is.EqualTo(body.animalId));
        Assert.That(json.GetProperty("fedAt").GetDateTime(), Is.EqualTo(body.currentTime));
        Api.Animals.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [TestCase(0, HttpStatusCode.BadRequest, ErrorType.ValidationError, "Feeding.InvalidId")]
    [TestCase(99, HttpStatusCode.NotFound, ErrorType.NotFound, "Food.NotFound")]
    [TestCase(8, HttpStatusCode.UnprocessableEntity, ErrorType.BusinessRuleViolation, "Food.IncompatibleDiet")]
    public async Task Feed_InvalidFood_ReturnsErrorWithoutSaving(
        int foodId, HttpStatusCode status, ErrorType type, string code)
    {
        Api.Foods.Setup(r => r.GetByIdAsync(8))
            .ReturnsAsync(Food.Create(8, "Яблоко", FoodCategory.Fruits, FoodUnit.Piece));
        var body = new { animalId = 1, employeeId = 7, foodId, currentTime = Now };

        using var response = await Client.PostAsJsonAsync("feeding", body);

        await AssertError(response, status, type, code);
        Api.Animals.Verify(r => r.SaveChangesAsync(), Times.Never);
    }
}
