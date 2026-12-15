using Moq;
using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Services;
using ZOOZoo.Domain.Domain.Entities;
using ZOOZoo.Domain.Domain.Enums;
using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;
using ZOOZoo.Domain.ValueObjects;

namespace ZOOZoo.Tests.Application;

[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class FeedAnimalServiceTests
{
    private readonly Mock<IAnimalRepository> animals = new();
    private readonly Mock<IEmployeeRepository> employees = new(MockBehavior.Strict);
    private readonly Mock<IFoodRepository> foods = new(MockBehavior.Strict);
    private readonly FeedAnimalService sut;
    private readonly Animal animal;
    private readonly FeedAnimalRequest request = new()
    {
        AnimalId = 1,
        EmployeeId = 2,
        FoodId = 3,
        CurrentTime = new DateTime(2026, 6, 15, 11, 0, 0)
    };

    public FeedAnimalServiceTests()
    {
        animal = new Animal(request.AnimalId, "Лев", 1, 1, HealthStatus.Healthy, true,
            FoodType.Carnivore, new FeedingWindow(new TimeOnly(10, 0), new TimeOnly(12, 0)));
        animals.Setup(r => r.GetByIdAsync(request.AnimalId)).ReturnsAsync(animal);
        employees.Setup(r => r.GetByIdAsync(request.EmployeeId))
            .ReturnsAsync(new Employee(request.EmployeeId, "Иван", EmployeeRole.Zookeeper, true));
        foods.Setup(r => r.GetByIdAsync(request.FoodId))
            .ReturnsAsync(Food.Create(request.FoodId, "Мясо", FoodCategory.Meat, FoodUnit.Kilogram));
        sut = new FeedAnimalService(animals.Object, employees.Object, foods.Object);
    }

    [Test]
    public async Task Execute_ValidFeeding_UpdatesAnimalAndSavesOnce()
    {
        var result = await sut.ExecuteAsync(request);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.AnimalId, Is.EqualTo(animal.Id));
        Assert.That(result.Value.FedAt, Is.EqualTo(request.CurrentTime));
        Assert.That(animal.LastFedAt, Is.EqualTo(request.CurrentTime));
        animals.Verify(r => r.UpdateAsync(animal), Times.Once);
        animals.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task Execute_MissingAnimal_ReturnsNotFound()
    {
        animals.Setup(r => r.GetByIdAsync(request.AnimalId)).ReturnsAsync((Animal?)null);

        var result = await sut.ExecuteAsync(request);

        AssertRejected(result, ErrorType.NotFound, "Animal.NotFound");
    }

    [Test]
    public async Task Execute_MissingEmployee_ReturnsNotFound()
    {
        employees.Setup(r => r.GetByIdAsync(request.EmployeeId)).ReturnsAsync((Employee?)null);

        var result = await sut.ExecuteAsync(request);

        AssertRejected(result, ErrorType.NotFound, "Employee.NotFound");
    }

    [Test]
    public async Task Execute_MissingFood_ReturnsNotFound()
    {
        foods.Setup(r => r.GetByIdAsync(request.FoodId)).ReturnsAsync((Food?)null);

        var result = await sut.ExecuteAsync(request);

        AssertRejected(result, ErrorType.NotFound, "Food.NotFound");
    }

    [TestCase(EmployeeRole.Zookeeper, false, "Employee.Unavailable")]
    [TestCase(EmployeeRole.Veterinarian, true, "Employee.ForbiddenOperation")]
    public async Task Execute_EmployeeCannotFeed_RejectsFeeding(EmployeeRole role, bool available, string code)
    {
        var employee = new Employee(request.EmployeeId, "Иван", role, available);
        employees.Setup(r => r.GetByIdAsync(employee.Id)).ReturnsAsync(employee);

        var result = await sut.ExecuteAsync(request);

        AssertRejected(result, ErrorType.BusinessRuleViolation, code);
    }

    [TestCase(FoodCategory.Meat, false, "Food.Unavailable")]
    [TestCase(FoodCategory.Fruits, true, "Food.IncompatibleDiet")]
    public async Task Execute_UnsuitableFood_RejectsFeeding(FoodCategory category, bool available, string code)
    {
        var food = Food.Create(request.FoodId, "Корм", category, FoodUnit.Kilogram, isAvailable: available);
        foods.Setup(r => r.GetByIdAsync(food.Id)).ReturnsAsync(food);

        var result = await sut.ExecuteAsync(request);

        AssertRejected(result, ErrorType.BusinessRuleViolation, code);
    }

    [Test]
    public async Task Execute_OutsideFeedingWindow_RejectsFeeding()
    {
        var lateRequest = request with { CurrentTime = request.CurrentTime.AddHours(2) };

        var result = await sut.ExecuteAsync(lateRequest);

        AssertRejected(result, ErrorType.BusinessRuleViolation, "Animal.FeedingRejected");
    }

    [Test]
    public async Task Execute_AlreadyFed_KeepsFirstFeedingTime()
    {
        var firstFeeding = request.CurrentTime.AddMinutes(-30);
        animal.Feed(FoodType.Carnivore, firstFeeding);

        var result = await sut.ExecuteAsync(request);

        AssertRejected(result, ErrorType.BusinessRuleViolation, "Animal.FeedingRejected", firstFeeding);
    }

    private void AssertRejected(Result<FeedAnimalResponse> result, ErrorType type, string code,
        DateTime? previousFeeding = null)
    {
        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Type, Is.EqualTo(type));
        Assert.That(result.Error.Code, Is.EqualTo(code));
        Assert.That(animal.LastFedAt, Is.EqualTo(previousFeeding));
        animals.Verify(r => r.UpdateAsync(It.IsAny<Animal>()), Times.Never);
        animals.Verify(r => r.SaveChangesAsync(), Times.Never);
    }
}
