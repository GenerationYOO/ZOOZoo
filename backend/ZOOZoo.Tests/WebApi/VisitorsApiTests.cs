using System.Net;
using System.Net.Http.Json;
using Moq;
using ZOOZoo.Application.Common.Results;

namespace ZOOZoo.Tests.WebApi;

public class VisitorsApiTests : ApiTestBase
{
    [Test]
    public async Task Create_ValidBody_ReturnsLocationAndVisitor()
    {
        var body = new { name = "  Анна  ", birthDate = "2000-02-29" };

        using var response = await Client.PostAsJsonAsync("visitors", body);

        var json = await ReadJson(response, HttpStatusCode.Created);
        Assert.That(response.Headers.Location, Is.Not.Null);
        Assert.That(json.GetProperty("id").TryGetInt32(out _), Is.True);
        Assert.That(json.GetProperty("name").GetString(), Is.EqualTo("Анна"));
        Assert.That(json.GetProperty("birthDate").GetString(), Is.EqualTo(body.birthDate));
        Api.Visitors.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [TestCase("   ", "2000-01-01", "Visitor.EmptyName")]
    [TestCase("Анна", "2026-06-16", "Visitor.InvalidBirthDate")]
    public async Task Create_InvalidVisitor_ReturnsBadRequest(string name, string birthDate, string code)
    {
        using var response = await Client.PostAsJsonAsync("visitors", new { name, birthDate });

        await AssertError(response, HttpStatusCode.BadRequest, ErrorType.ValidationError, code);
        Api.Visitors.Verify(r => r.SaveChangesAsync(), Times.Never);
    }
}
