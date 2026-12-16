using Moq;
using ZOOZoo.Application.Abstractions;
using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Services;
using ZOOZoo.Domain.Domain.Enums;
using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;
using ZOOZoo.Domain.ValueObjects;

namespace ZOOZoo.Tests;

[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class CheckAccessServiceTests
{
    private static readonly DateTime currentTime = new(2026, 6, 15, 10, 0, 0);
    private readonly Mock<IVisitorRepository> visitors = new(MockBehavior.Strict);
    private readonly Mock<ITicketRepository> tickets = new(MockBehavior.Strict);
    private readonly Mock<IZoneRepository> zones = new(MockBehavior.Strict);
    private readonly Mock<IClock> clock = new();
    private readonly CheckAccessService sut;

    public CheckAccessServiceTests()
    {
        clock.SetupGet(value => value.Now).Returns(currentTime);
        sut = new CheckAccessService(visitors.Object, tickets.Object, zones.Object, clock.Object);
    }

    [Test]
    public async Task ExecuteAsync_WhenAllRequirementsAreMet_AllowsAccess()
    {
        var visitor = NewVisitor();
        var ticket = NewTicket(visitor, AccessLevel.Basic);
        var zone = NewZone();
        Setup(visitor, ticket, zone);

        var result = await sut.ExecuteAsync(NewRequest());

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.IsAllowed, Is.True);
        Assert.That(result.Value.DenialReason, Is.Null);
    }

    [Test]
    public async Task ExecuteAsync_WhenRequestIsNull_ReturnsValidationFailure()
    {
        var result = await sut.ExecuteAsync(null!);

        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.ValidationError));
        Assert.That(result.Error.Code, Is.EqualTo("Access.NullRequest"));
    }

    [TestCase(0, 1, 1)]
    [TestCase(1, -1, 1)]
    [TestCase(1, 1, 0)]
    public async Task ExecuteAsync_InvalidId_ReturnsValidationFailure(int visitorId, int ticketId, int zoneId)
    {
        var result = await sut.ExecuteAsync(NewRequest(visitorId, ticketId, zoneId));

        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.ValidationError));
        Assert.That(result.Error.Code, Is.EqualTo("Access.InvalidId"));
    }

    [TestCase(2, 1, 1, "Посетитель не найден.")]
    [TestCase(1, 2, 1, "Билет не найден.")]
    [TestCase(1, 1, 2, "Зона не найдена.")]
    public async Task ExecuteAsync_MissingEntity_DeniesAccess(int visitorId, int ticketId, int zoneId, string reason)
    {
        var visitor = NewVisitor();
        Setup(visitor, NewTicket(visitor, AccessLevel.Basic), NewZone());
        visitors.Setup(r => r.GetByIdAsync(2)).ReturnsAsync((Visitor?)null);
        tickets.Setup(r => r.GetByIdAsync(2)).ReturnsAsync((Ticket?)null);
        zones.Setup(r => r.GetByIdAsync(2)).ReturnsAsync((Zone?)null);

        var result = await sut.ExecuteAsync(NewRequest(visitorId, ticketId, zoneId));

        AssertDenied(result, reason);
    }

    [Test]
    public async Task ExecuteAsync_AtOpeningOnMinimumAgeBirthday_AllowsAccess()
    {
        var visitor = NewVisitor(birthDate: new DateOnly(2008, 6, 15));
        Setup(visitor, NewTicket(visitor, AccessLevel.Basic), NewZone(minimumAge: 18));
        clock.SetupGet(c => c.Now).Returns(currentTime.Date.AddHours(9));

        var result = await sut.ExecuteAsync(NewRequest());

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.IsAllowed, Is.True);
    }

    [Test]
    public async Task ExecuteAsync_WhenTicketBelongsToAnotherVisitor_DeniesAccess()
    {
        var visitor = NewVisitor();
        var ticket = NewTicket(NewVisitor(id: 2), AccessLevel.Basic);
        Setup(visitor, ticket, NewZone());

        var result = await sut.ExecuteAsync(NewRequest());

        AssertDenied(result, "Билет не принадлежит посетителю.");
    }

    [TestCase(2026, 6, 14, "Срок действия билета истёк или ещё не начался.")]
    [TestCase(2026, 6, 16, "Срок действия билета истёк или ещё не начался.")]
    public async Task ExecuteAsync_WhenTicketIsNotValidAtTheRequestedTime_DeniesAccess(
        int year, int month, int day, string expectedReason)
    {
        var requestedTime = new DateTime(year, month, day, 10, 0, 0);
        clock.SetupGet(value => value.Now).Returns(requestedTime);
        var visitor = NewVisitor();
        var ticket = day == 16
            ? NewTicket(visitor, AccessLevel.Basic, validFrom: currentTime.AddDays(-1), validTo: currentTime)
            : NewTicket(visitor, AccessLevel.Basic, validFrom: currentTime.AddDays(1), validTo: currentTime.AddDays(2));
        Setup(visitor, ticket, NewZone());

        var result = await sut.ExecuteAsync(NewRequest());

        AssertDenied(result, expectedReason);
    }

    [Test]
    public async Task ExecuteAsync_WhenZoneIsUnavailable_DeniesAccess()
    {
        var visitor = NewVisitor();
        Setup(visitor, NewTicket(visitor, AccessLevel.Basic), NewZone(isAvailable: false));

        var result = await sut.ExecuteAsync(NewRequest());

        AssertDenied(result, "Зона недоступна.");
    }

    [TestCase(18)]
    [TestCase(20)]
    public async Task ExecuteAsync_WhenZoneIsClosed_DeniesAccess(int hour)
    {
        var visitor = NewVisitor();
        clock.SetupGet(value => value.Now).Returns(currentTime.Date.AddHours(hour));
        Setup(visitor, NewTicket(visitor, AccessLevel.Basic), NewZone());

        var result = await sut.ExecuteAsync(NewRequest());

        AssertDenied(result, "Зона закрыта в указанное время.");
    }

    [Test]
    public async Task ExecuteAsync_WhenVisitorIsYoungerThanMinimumAge_DeniesAccess()
    {
        var visitor = NewVisitor(birthDate: new DateOnly(2010, 6, 16));
        Setup(visitor, NewTicket(visitor, AccessLevel.Basic), NewZone(minimumAge: 18));

        var result = await sut.ExecuteAsync(NewRequest());

        AssertDenied(result, "Для посещения зоны необходим возраст не менее 18 лет.");
    }

    [Test]
    public async Task ExecuteAsync_WhenTicketAccessLevelIsInsufficient_DeniesAccess()
    {
        var visitor = NewVisitor();
        Setup(visitor, NewTicket(visitor, AccessLevel.Basic), NewZone(requiredAccessLevel: AccessLevel.Premium));

        var result = await sut.ExecuteAsync(NewRequest());

        AssertDenied(result, "Уровень доступа билета недостаточен.");
    }

    [Test]
    public async Task ExecuteAsync_WhenAccessPolicyRejectsTicket_DeniesAccess()
    {
        var visitor = NewVisitor();
        Setup(
            visitor,
            NewTicket(visitor, AccessLevel.Premium),
            NewZone(accessPolicy: AccessPolicy.StaffOnly));

        var result = await sut.ExecuteAsync(NewRequest());

        AssertDenied(result, "Политика доступа зоны запрещает проход.");
    }

    private void Setup(Visitor visitor, Ticket ticket, Zone zone)
    {
        visitors.Setup(repository => repository.GetByIdAsync(visitor.Id)).ReturnsAsync(visitor);
        tickets.Setup(repository => repository.GetByIdAsync(ticket.Id)).ReturnsAsync(ticket);
        zones.Setup(repository => repository.GetByIdAsync(zone.Id)).ReturnsAsync(zone);
    }

    private static void AssertDenied(Result<CheckAccessResponse> result, string expectedReason)
    {
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.IsAllowed, Is.False);
        Assert.That(result.Value.DenialReason, Is.EqualTo(expectedReason));
    }

    private static CheckAccessRequest NewRequest(
        int visitorId = 1,
        int ticketId = 1,
        int zoneId = 1) => new()
    {
        VisitorId = visitorId,
        TicketId = ticketId,
        ZoneId = zoneId
    };

    private static Visitor NewVisitor(int id = 1, DateOnly? birthDate = null) =>
        new(id, "Тестовый посетитель", birthDate ?? new DateOnly(1990, 1, 1), DateOnly.FromDateTime(currentTime));

    private static Ticket NewTicket(
        Visitor visitor,
        AccessLevel accessLevel,
        DateTime? validFrom = null,
        DateTime? validTo = null)
    {
        var ticketType = TicketType.Create(
            id: 1,
            code: "TEST",
            name: "Тестовый билет",
            basePrice: 100,
            accessLevel: accessLevel,
            pricingStrategyCode: PricingStrategy.Fixed);

        return Ticket.Create(
            id: 1,
            visitor: visitor,
            ticketType: ticketType,
            validFrom: validFrom ?? currentTime.AddDays(-1),
            validTo: validTo ?? currentTime.AddDays(1),
            price: 100,
            createdAt: currentTime.AddDays(-2),
            currentTime: currentTime);
    }

    private static Zone NewZone(
        bool isAvailable = true,
        int minimumAge = 1,
        AccessLevel requiredAccessLevel = AccessLevel.Basic,
        AccessPolicy accessPolicy = AccessPolicy.Open) => new(
            id: 1,
            name: "Тестовая зона",
            accessPolicyCode: accessPolicy,
            interactionPolicyCode: InteractionPolicy.Allowed,
            requiredAccessLevel: requiredAccessLevel,
            minVisitorAge: minimumAge,
            openingHours: new OpeningHours(new TimeOnly(9, 0), new TimeOnly(18, 0)),
            isAvailable: isAvailable);
}
