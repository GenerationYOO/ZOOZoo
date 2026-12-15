using System.Net;
using System.Text;
using Moq;
using ZOOZoo.Application.Queries.Services;

namespace ZOOZoo.Tests.WebApi;

public class MiddlewareTests : ApiTestBase
{
    [Test]
    public async Task UnhandledException_ReturnsErrorPageWithoutExceptionDetails()
    {
        const string internalMessage = "Test repository exception";
        Api.ZoneQueries.Setup(r => r.GetListAsync(It.IsAny<GetZonesQuery>()))
            .ThrowsAsync(new InvalidOperationException(internalMessage));

        using var response = await Client.GetAsync("zones");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
        Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("text/html"));
        var html = await response.Content.ReadAsStringAsync();
        Assert.That(html, Does.Contain("Request ID:"));
        Assert.That(html, Does.Not.Contain(internalMessage));
    }

    [TestCase("{")]
    [TestCase("{}")]
    [TestCase("{\"name\":\"Анна\",\"birthDate\":\"invalid\"}")]
    public async Task InvalidJsonOrMissingFields_ReturnsValidationProblem(string json)
    {
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        using var response = await Client.PostAsync("visitors", content);

        await AssertValidationProblem(response);
        Api.Visitors.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task UnsupportedContentType_ReturnsUnsupportedMediaType()
    {
        using var content = new StringContent("test", Encoding.UTF8, "text/plain");

        using var response = await Client.PostAsync("visitors", content);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.UnsupportedMediaType));
        Api.Visitors.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task WrongHttpMethod_ReturnsMethodNotAllowed()
    {
        using var response = await Client.PostAsync("zones", null);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.MethodNotAllowed));
        Assert.That(response.Content.Headers.Allow, Does.Contain("GET"));
    }
}
