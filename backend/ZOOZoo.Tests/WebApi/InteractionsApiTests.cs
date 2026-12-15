using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Moq;
using ZOOZoo.Application.Common.Results;

namespace ZOOZoo.Tests.WebApi;

public class InteractionsApiTests : ApiTestBase
{
    [Test]
    public async Task Check_AllowedContact_ReturnsAllowed()
    {
        SetupVisitorAndTicket();
        Api.Animals.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(NewAnimal());
        var body = new { visitorId = 3, ticketId = 5, animalId = 1 };

        using var response = await Client.PostAsJsonAsync("interactions/check", body);

        var json = await ReadJson(response, HttpStatusCode.OK);
        Assert.That(json.GetProperty("isAllowed").GetBoolean(), Is.True);
        Assert.That(json.GetProperty("denialReason").ValueKind, Is.EqualTo(JsonValueKind.Null));
    }

    [TestCase(1, "Контакт с данным животным запрещён.")]
    [TestCase(99, "Животное не найдено.")]
    public async Task Check_DeniedContact_ReturnsForbiddenWithReason(int animalId, string reason)
    {
        SetupVisitorAndTicket();
        Api.Animals.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(NewAnimal(interactionAllowed: false));

        using var response = await Client.PostAsJsonAsync("interactions/check", new { visitorId = 3, ticketId = 5, animalId });

        var json = await ReadJson(response, HttpStatusCode.Forbidden);
        Assert.That(json.GetProperty("isAllowed").GetBoolean(), Is.False);
        Assert.That(json.GetProperty("denialReason").GetString(), Is.EqualTo(reason));
    }

    [Test]
    public async Task Check_InvalidAnimalId_ReturnsBadRequest()
    {
        var body = new { visitorId = 3, ticketId = 5, animalId = 0 };

        using var response = await Client.PostAsJsonAsync("interactions/check", body);

        await AssertError(response, HttpStatusCode.BadRequest, ErrorType.ValidationError, "Interaction.InvalidId");
    }
}
