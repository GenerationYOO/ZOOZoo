using System.Net;
using System.Net.Http.Json;
using Moq;
using ZOOZoo.Application.Common.Results;

namespace ZOOZoo.Tests.WebApi;

public class TicketsApiTests : ApiTestBase
{
    [Test]
    public async Task Create_ValidBody_ReturnsPriceAndValidityPeriod()
    {
        SetupVisitorAndTicket();
        var body = new { visitorId = 3, ticketTypeId = 4, validFrom = Now, validTo = Now.AddHours(5) };

        using var response = await Client.PostAsJsonAsync("tickets", body);

        var json = await ReadJson(response, HttpStatusCode.Created);
        Assert.That(json.GetProperty("id").TryGetInt32(out _), Is.True);
        Assert.That(json.GetProperty("visitorId").GetInt32(), Is.EqualTo(body.visitorId));
        Assert.That(json.GetProperty("ticketTypeId").GetInt32(), Is.EqualTo(body.ticketTypeId));
        Assert.That(json.GetProperty("price").GetDecimal(), Is.EqualTo(500.50m));
        Assert.That(json.GetProperty("createdAt").GetDateTime(), Is.EqualTo(Now));
        var period = json.GetProperty("validityPeriod");
        Assert.That(period.GetProperty("validFrom").GetDateTime(), Is.EqualTo(body.validFrom));
        Assert.That(period.GetProperty("validTo").GetDateTime(), Is.EqualTo(body.validTo));
        Api.Tickets.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [TestCase(99, 4, "Visitor.NotFound")]
    [TestCase(3, 99, "TicketType.NotFound")]
    public async Task Create_MissingEntity_ReturnsNotFound(int visitorId, int ticketTypeId, string code)
    {
        SetupVisitorAndTicket();
        var body = new { visitorId, ticketTypeId, validFrom = Now, validTo = Now.AddDays(1) };

        using var response = await Client.PostAsJsonAsync("tickets", body);

        await AssertError(response, HttpStatusCode.NotFound, ErrorType.NotFound, code);
        Api.Tickets.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task Create_EmptyPeriod_ReturnsBadRequest()
    {
        var body = new { visitorId = 3, ticketTypeId = 4, validFrom = Now, validTo = Now };

        using var response = await Client.PostAsJsonAsync("tickets", body);

        await AssertError(response, HttpStatusCode.BadRequest, ErrorType.ValidationError, "Ticket.InvalidPeriod");
    }
}
