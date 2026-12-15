using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ZOOZoo.Application.Common.Results;

namespace ZOOZoo.Tests.WebApi;

public class AccessApiTests : ApiTestBase
{
    [Test]
    public async Task Check_ValidTicketAndOpenZone_ReturnsAllowed()
    {
        SetupVisitorAndTicket();
        var body = new { visitorId = 3, ticketId = 5, zoneId = 2 };

        using var response = await Client.PostAsJsonAsync("access/check", body);

        var json = await ReadJson(response, HttpStatusCode.OK);
        Assert.That(json.GetProperty("isAllowed").GetBoolean(), Is.True);
        Assert.That(json.GetProperty("denialReason").ValueKind, Is.EqualTo(JsonValueKind.Null));
    }

    [TestCase(3, 99, 2, "Билет не найден.")]
    [TestCase(3, 5, 99, "Зона не найдена.")]
    [TestCase(99, 5, 2, "Посетитель не найден.")]
    public async Task Check_MissingEntity_ReturnsForbiddenWithReason(
        int visitorId, int ticketId, int zoneId, string reason)
    {
        SetupVisitorAndTicket();

        using var response = await Client.PostAsJsonAsync("access/check", new { visitorId, ticketId, zoneId });

        var json = await ReadJson(response, HttpStatusCode.Forbidden);
        Assert.That(json.GetProperty("isAllowed").GetBoolean(), Is.False);
        Assert.That(json.GetProperty("denialReason").GetString(), Is.EqualTo(reason));
    }

    [Test]
    public async Task Check_InvalidId_ReturnsBadRequest()
    {
        var body = new { visitorId = 0, ticketId = 5, zoneId = 2 };

        using var response = await Client.PostAsJsonAsync("access/check", body);

        await AssertError(response, HttpStatusCode.BadRequest, ErrorType.ValidationError, "Access.InvalidId");
    }
}
