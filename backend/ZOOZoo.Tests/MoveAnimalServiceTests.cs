using Moq;
using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Services;
using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;
using ZOOZoo.Domain.ValueObjects;

namespace ZOOZoo.Tests;

public class MoveAnimalServiceTests
{
    private Mock<IAnimalRepository> animals = null!;
    private Mock<IZoneRepository> zones = null!;
    private MoveAnimalService sut = null!;

    [SetUp]
    public void SetUp()
    {
        animals = new Mock<IAnimalRepository>();
        zones = new Mock<IZoneRepository>();
        sut = new MoveAnimalService(animals.Object, zones.Object);
    }

    private static Animal NewAnimal(int id, int zoneId) => new(
        id: id,
        name: "Лев",
        speciesId: 1,
        zoneId: zoneId,
        healthStatus: HealthStatus.Healthy,
        interactionAllowed: true,
        dietType: FoodType.Carnivore,
        feedingWindow: new FeedingWindow(new TimeOnly(10, 0), new TimeOnly(12, 0)));

    private static Zone NewZone(int id) => new(
        id,
        $"Зона-{id}",
        AccessPolicy.Open,
        InteractionPolicy.Allowed,
        AccessLevel.Basic,
        1,
        new OpeningHours(new TimeOnly(9, 0), new TimeOnly(18, 0)),
        true);

    [Test]
    public async Task Execute_AnimalNotFound_ReturnsNotFound()
    {
        animals.Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
               .ReturnsAsync((Animal?)null);

        var result = await sut.ExecuteAsync(new MoveAnimalRequest { AnimalId = 1, NewZoneId = 2 });

        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
        Assert.That(result.Error.Code, Is.EqualTo("Animal.NotFound"));
        animals.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task Execute_ZoneNotFound_ReturnsNotFound()
    {
        var animal = NewAnimal(id: 1, zoneId: 1);
        animals.Setup(r => r.GetByIdAsync(animal.Id, It.IsAny<CancellationToken>())).ReturnsAsync(animal);
        zones.Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
             .ReturnsAsync((Zone?)null);

        var result = await sut.ExecuteAsync(new MoveAnimalRequest { AnimalId = animal.Id, NewZoneId = 2 });

        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
        Assert.That(result.Error.Code, Is.EqualTo("Zone.NotFound"));
        animals.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task Execute_SameZone_ReturnsConflict_AndDoesNotChangeAnimal()
    {
        var animal = NewAnimal(id: 1, zoneId: 5);
        animals.Setup(r => r.GetByIdAsync(animal.Id, It.IsAny<CancellationToken>())).ReturnsAsync(animal);
        zones.Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(NewZone(5));

        var result = await sut.ExecuteAsync(new MoveAnimalRequest { AnimalId = animal.Id, NewZoneId = 5 });

        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.Conflict));
        Assert.That(result.Error.Code, Is.EqualTo("Animal.SameZone"));
        Assert.That(animal.ZoneId, Is.EqualTo(5));
        animals.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task Execute_ValidMove_ChangesZoneAndSaves()
    {
        var animal = NewAnimal(id: 1, zoneId: 1);
        animals.Setup(r => r.GetByIdAsync(animal.Id, It.IsAny<CancellationToken>())).ReturnsAsync(animal);
        zones.Setup(r => r.GetByIdAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(NewZone(2));

        var result = await sut.ExecuteAsync(new MoveAnimalRequest { AnimalId = animal.Id, NewZoneId = 2 });

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(animal.ZoneId, Is.EqualTo(2));
        Assert.That(result.Value!.ZoneId, Is.EqualTo(2));
        animals.Verify(r => r.UpdateAsync(animal, It.IsAny<CancellationToken>()), Times.Once);
        animals.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Execute_InvalidIds_ReturnsValidationError_AndDoesNotSave()
    {
        var result = await sut.ExecuteAsync(new MoveAnimalRequest { AnimalId = 0, NewZoneId = 2 });

        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.ValidationError));
        animals.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
