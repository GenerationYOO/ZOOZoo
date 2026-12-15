using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Moq;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Domain.Domain.Enums;
using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;
using ZOOZoo.Domain.ValueObjects;

namespace ZOOZoo.Tests.WebApi;

[Category("WebApi")]
public abstract class ApiTestBase
{
    protected TestWebApplicationFactory Api { get; private set; } = null!;
    protected HttpClient Client { get; private set; } = null!;
    protected static DateTime Now => TestWebApplicationFactory.Now;

    [SetUp]
    public void StartApi()
    {
        Api = new TestWebApplicationFactory();
        Client = Api.CreateClient(new()
        {
            BaseAddress = new Uri("https://localhost/api/v1/"),
            AllowAutoRedirect = false
        });
    }

    [TearDown]
    public async Task StopApi()
    {
        Client?.Dispose();
        await Api.DisposeAsync();
    }

    protected static async Task<JsonElement> ReadJson(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.That(response.StatusCode, Is.EqualTo(expected));
        Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/json"));
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    protected static async Task AssertError(HttpResponseMessage response, HttpStatusCode status,
        ErrorType type, string code)
    {
        var json = await ReadJson(response, status);
        Assert.That(json.GetProperty("type").GetInt32(), Is.EqualTo((int)type));
        Assert.That(json.GetProperty("code").GetString(), Is.EqualTo(code));
        Assert.That(json.GetProperty("description").GetString(), Is.Not.Empty);
    }

    protected static async Task AssertValidationProblem(HttpResponseMessage response)
    {
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.That(problem.GetProperty("status").GetInt32(), Is.EqualTo(400));
        Assert.That(problem.GetProperty("errors").EnumerateObject(), Is.Not.Empty);
    }

    protected static Animal NewAnimal(bool interactionAllowed = true) => new(
        1, "Лев", 1, 2, HealthStatus.Healthy, interactionAllowed, FoodType.Carnivore,
        new FeedingWindow(new TimeOnly(10, 0), new TimeOnly(12, 0)));

    protected static Zone NewZone(int id) => new(
        id, "Саванна", AccessPolicy.Open, InteractionPolicy.Allowed, AccessLevel.Basic, 1,
        new OpeningHours(new TimeOnly(9, 0), new TimeOnly(18, 0)), true);

    protected void SetupVisitorAndTicket()
    {
        var visitor = new Visitor(3, "Анна", new DateOnly(2000, 5, 1), DateOnly.FromDateTime(Now));
        var type = TicketType.Create(4, "STD", "Стандарт", 500.50m, AccessLevel.Standard, PricingStrategy.Fixed);
        var ticket = Ticket.Create(5, visitor, type, Now.Date, Now.Date.AddDays(1), type.BasePrice, Now, Now);

        Api.Visitors.Setup(r => r.GetByIdAsync(visitor.Id)).ReturnsAsync(visitor);
        Api.TicketTypes.Setup(r => r.GetByIdAsync(type.Id)).ReturnsAsync(type);
        Api.Tickets.Setup(r => r.GetByIdAsync(ticket.Id)).ReturnsAsync(ticket);
        Api.Zones.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(NewZone(2));
    }
}
