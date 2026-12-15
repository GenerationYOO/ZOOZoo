using Moq;
using ZOOZoo.Application.Abstractions;
using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Services;
using ZOOZoo.Domain.Domain.Enums;
using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;
using ZOOZoo.Domain.ValueObjects;

namespace ZOOZoo.Tests.Application;

[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class CheckInteractionServiceTests
{
    private const int ZoneId = 4;
    private static readonly DateTime currentTime = new(2026, 6, 15, 11, 0, 0);
    private readonly Mock<IAnimalRepository> animals = new(MockBehavior.Strict);
    private readonly Mock<IZoneRepository> zones = new(MockBehavior.Strict);
    private readonly Mock<IClock> clock = new();
    private readonly CheckInteractionService sut;
    private readonly CheckInteractionRequest request = new() { VisitorId = 1, TicketId = 2, AnimalId = 3 };

    public CheckInteractionServiceTests()
    {
        var visitors = new Mock<IVisitorRepository>(MockBehavior.Strict);
        var tickets = new Mock<ITicketRepository>(MockBehavior.Strict);
        var visitor = new Visitor(request.VisitorId, "Иван", new DateOnly(1990, 1, 1), DateOnly.FromDateTime(currentTime));
        var type = TicketType.Create(1, "STD", "Стандарт", 100m, AccessLevel.Standard, PricingStrategy.Fixed);
        var ticket = Ticket.Create(request.TicketId, visitor, type, currentTime.Date, currentTime.Date.AddDays(1),
            type.BasePrice, currentTime.AddDays(-1), currentTime);

        visitors.Setup(r => r.GetByIdAsync(visitor.Id)).ReturnsAsync(visitor);
        tickets.Setup(r => r.GetByIdAsync(ticket.Id)).ReturnsAsync(ticket);
        animals.Setup(r => r.GetByIdAsync(request.AnimalId)).ReturnsAsync(NewAnimal());
        zones.Setup(r => r.GetByIdAsync(ZoneId)).ReturnsAsync(NewZone());
        clock.SetupGet(c => c.Now).Returns(currentTime);

        var access = new CheckAccessService(visitors.Object, tickets.Object, zones.Object, clock.Object);
        sut = new CheckInteractionService(access, zones.Object, animals.Object);
    }

    private Animal NewAnimal(HealthStatus health = HealthStatus.Healthy, bool allowed = true) => new(
        request.AnimalId, "Коза", 1, ZoneId, health, allowed, FoodType.Herbivore,
        new FeedingWindow(new TimeOnly(10, 0), new TimeOnly(12, 0)));

    private static Zone NewZone(InteractionPolicy policy = InteractionPolicy.Allowed) => new(
        ZoneId, "Контактная зона", AccessPolicy.Open, policy, AccessLevel.Basic, 1,
        new OpeningHours(new TimeOnly(9, 0), new TimeOnly(18, 0)), true);

    [Test]
    public async Task Execute_AllRequirementsMet_AllowsInteraction()
    {
        var result = await sut.ExecuteAsync(request);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.IsAllowed, Is.True);
        Assert.That(result.Value.DenialReason, Is.Null);
    }

    [Test]
    public async Task Execute_InvalidAnimalId_ReturnsValidationError()
    {
        var result = await sut.ExecuteAsync(request with { AnimalId = 0 });

        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.ValidationError));
        Assert.That(result.Error.Code, Is.EqualTo("Interaction.InvalidId"));
    }

    [Test]
    public async Task Execute_MissingAnimal_DeniesInteraction()
    {
        animals.Setup(r => r.GetByIdAsync(request.AnimalId)).ReturnsAsync((Animal?)null);

        var result = await sut.ExecuteAsync(request);

        AssertDenied(result, "Животное не найдено.");
    }

    [Test]
    public async Task Execute_MissingZone_DeniesInteraction()
    {
        zones.Setup(r => r.GetByIdAsync(ZoneId)).ReturnsAsync((Zone?)null);

        var result = await sut.ExecuteAsync(request);

        AssertDenied(result, "Зона животного не найдена.");
    }

    [Test]
    public async Task Execute_AccessDenied_ReturnsAccessDenialReason()
    {
        clock.SetupGet(c => c.Now).Returns(currentTime.Date.AddHours(18));

        var result = await sut.ExecuteAsync(request);

        AssertDenied(result, "Зона закрыта в указанное время.");
    }

    [TestCase(HealthStatus.Healthy, false, "Контакт с данным животным запрещён.")]
    [TestCase(HealthStatus.Sick, true, "Животное сейчас нездорово, взаимодействие запрещено.")]
    public async Task Execute_AnimalCannotInteract_DeniesInteraction(HealthStatus health, bool allowed, string reason)
    {
        animals.Setup(r => r.GetByIdAsync(request.AnimalId)).ReturnsAsync(NewAnimal(health, allowed));

        var result = await sut.ExecuteAsync(request);

        AssertDenied(result, reason);
    }

    [Test]
    public async Task Execute_ZoneForbidsContact_DeniesInteraction()
    {
        zones.Setup(r => r.GetByIdAsync(ZoneId)).ReturnsAsync(NewZone(InteractionPolicy.Forbidden));

        var result = await sut.ExecuteAsync(request);

        AssertDenied(result, "Политика взаимодействия зоны запрещает контакт с животными.");
    }

    private static void AssertDenied(Result<CheckInteractionResponse> result, string reason)
    {
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.IsAllowed, Is.False);
        Assert.That(result.Value.DenialReason, Is.EqualTo(reason));
    }
}
