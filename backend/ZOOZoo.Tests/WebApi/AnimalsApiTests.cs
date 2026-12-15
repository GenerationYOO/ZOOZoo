using System.Net;
using System.Net.Http.Json;
using Moq;
using ZOOZoo.Application.Common.Results;

namespace ZOOZoo.Tests.WebApi;

public class AnimalsApiTests : ApiTestBase
{
    [Test]
    public async Task MoveAnimal_ValidZone_UsesRouteIdAndReturnsNewZone()
    {
        var animal = NewAnimal();
        Api.Animals.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(animal);
        Api.Zones.Setup(r => r.GetByIdAsync(8)).ReturnsAsync(NewZone(8));

        using var response = await Client.PatchAsJsonAsync("animals/1/zone", new { newZoneId = 8 });

        var json = await ReadJson(response, HttpStatusCode.OK);
        Assert.That(json.GetProperty("animalId").GetInt32(), Is.EqualTo(1));
        Assert.That(json.GetProperty("zoneId").GetInt32(), Is.EqualTo(8));
        Assert.That(animal.ZoneId, Is.EqualTo(8));
        Api.Animals.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [TestCase(0, HttpStatusCode.BadRequest, ErrorType.ValidationError, "Zone.InvalidId")]
    [TestCase(9, HttpStatusCode.NotFound, ErrorType.NotFound, "Zone.NotFound")]
    [TestCase(2, HttpStatusCode.Conflict, ErrorType.Conflict, "Animal.SameZone")]
    public async Task MoveAnimal_InvalidDestination_ReturnsError(
        int newZoneId, HttpStatusCode status, ErrorType type, string code)
    {
        Api.Animals.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(NewAnimal());
        Api.Zones.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(NewZone(2));

        using var response = await Client.PatchAsJsonAsync("animals/1/zone", new { newZoneId });

        await AssertError(response, status, type, code);
        Api.Animals.Verify(r => r.SaveChangesAsync(), Times.Never);
    }
}
