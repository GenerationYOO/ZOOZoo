using Moq;
using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Services;
using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Tests.Application;

[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class CreateAnimalServiceTests
{
    private readonly Mock<IAnimalRepository> animals = new();
    private readonly Mock<ISpeciesRepository> species = new();
    private readonly Mock<IZoneRepository> zones = new();
    private readonly CreateAnimalService sut;

    private readonly CreateAnimalRequest request = new()
    {
        Name = "  Лев  ",
        SpeciesId = 2,
        ZoneId = 3,
        HealthStatus = HealthStatus.Healthy,
        InteractionAllowed = true,
        DietType = FoodType.Carnivore,
        FeedingFrom = new TimeOnly(22, 0),
        FeedingTo = new TimeOnly(2, 0)
    };

    public CreateAnimalServiceTests()
    {
        species.Setup(r => r.ExistsAsync(request.SpeciesId)).ReturnsAsync(true);
        zones.Setup(r => r.ExistsAsync(request.ZoneId)).ReturnsAsync(true);
        sut = new CreateAnimalService(animals.Object, species.Object, zones.Object);
    }

    [Test]
    public async Task Execute_ValidRequest_TrimsNameAndSavesAnimal()
    {
        var result = await sut.ExecuteAsync(request);

        Assert.That(result.IsSuccess, Is.True);
        animals.Verify(r => r.AddAsync(It.Is<Animal>(a =>
            a.Name == "Лев" && a.SpeciesId == request.SpeciesId && a.ZoneId == request.ZoneId &&
            a.DietType == request.DietType && a.HealthStatus == request.HealthStatus &&
            a.InteractionAllowed == request.InteractionAllowed &&
            a.FeedingWindow.Start == request.FeedingFrom && a.FeedingWindow.End == request.FeedingTo)), Times.Once);
        animals.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task Execute_MissingSpecies_ReturnsNotFound()
    {
        species.Setup(r => r.ExistsAsync(request.SpeciesId)).ReturnsAsync(false);

        var result = await sut.ExecuteAsync(request);

        AssertRejected(result, ErrorType.NotFound, "Species.NotFound");
    }

    [Test]
    public async Task Execute_MissingZone_ReturnsNotFound()
    {
        zones.Setup(r => r.ExistsAsync(request.ZoneId)).ReturnsAsync(false);

        var result = await sut.ExecuteAsync(request);

        AssertRejected(result, ErrorType.NotFound, "Zone.NotFound");
    }

    [TestCase("  ", 2, 3, "Animal.EmptyName")]
    [TestCase("Лев", 0, 3, "Animal.InvalidSpeciesId")]
    [TestCase("Лев", 2, -1, "Animal.InvalidZoneId")]
    public async Task Execute_InvalidData_ReturnsValidationError(string name, int speciesId, int zoneId, string code)
    {
        var invalid = request with { Name = name, SpeciesId = speciesId, ZoneId = zoneId };

        var result = await sut.ExecuteAsync(invalid);

        AssertRejected(result, ErrorType.ValidationError, code);
    }

    [Test]
    public async Task Execute_EqualFeedingTimes_ReturnsValidationError()
    {
        var result = await sut.ExecuteAsync(request with { FeedingTo = request.FeedingFrom });

        AssertRejected(result, ErrorType.ValidationError, "Animal.InvalidFeedingWindow");
    }

    private void AssertRejected(Result<int> result, ErrorType type, string code)
    {
        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Type, Is.EqualTo(type));
        Assert.That(result.Error.Code, Is.EqualTo(code));
        animals.Verify(r => r.AddAsync(It.IsAny<Animal>()), Times.Never);
        animals.Verify(r => r.SaveChangesAsync(), Times.Never);
    }
}
