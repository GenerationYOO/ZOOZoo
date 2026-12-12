using Moq;
using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Services;
using ZOOZoo.Domain.Domain.Enums;
using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;
using ZOOZoo.Domain.ValueObjects;

namespace ZOOZoo.Tests;

public class CheckAccessServiceTests
{
    private static readonly DateTime currentTime = new(2026, 6, 15, 10, 0, 0);
    private readonly Mock<IVisitorRepository> visitors = new();
    private readonly Mock<ITicketRepository> tickets = new();
    private readonly Mock<IZoneRepository> zones = new();
    private readonly CheckAccessService sut;

    public CheckAccessServiceTests()
    {
        sut = new CheckAccessService(visitors.Object, tickets.Object, zones.Object);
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

    [Test]
    public async Task ExecuteAsync_WhenAnIdIsInvalid_ReturnsValidationFailureWithoutLoadingEntities()
    {
        var result = await sut.ExecuteAsync(NewRequest(visitorId: 0));

        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Code, Is.EqualTo("Access.InvalidId"));
        visitors.Verify(repository => repository.GetByIdAsync(It.IsAny<int>()), Times.Never);
        tickets.Verify(repository => repository.GetByIdAsync(It.IsAny<int>()), Times.Never);
        zones.Verify(repository => repository.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Test]
    public async Task ExecuteAsync_WhenVisitorIsMissing_ReturnsDenialReason()
    {
        var result = await sut.ExecuteAsync(NewRequest());

        AssertDenied(result, "Посетитель не найден.");
    }

    [Test]
    public async Task ExecuteAsync_WhenTicketIsMissing_ReturnsDenialReason()
    {
        visitors.Setup(repository => repository.GetByIdAsync(1)).ReturnsAsync(NewVisitor());

        var result = await sut.ExecuteAsync(NewRequest());

        AssertDenied(result, "Билет не найден.");
    }

    [Test]
    public async Task ExecuteAsync_WhenZoneIsMissing_ReturnsDenialReason()
    {
        var visitor = NewVisitor();
        var ticket = NewTicket(visitor, AccessLevel.Basic);
        visitors.Setup(repository => repository.GetByIdAsync(1)).ReturnsAsync(visitor);
        tickets.Setup(repository => repository.GetByIdAsync(1)).ReturnsAsync(ticket);

        var result = await sut.ExecuteAsync(NewRequest());

        AssertDenied(result, "Зона не найдена.");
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
        var visitor = NewVisitor();
        var ticket = NewTicket(visitor, AccessLevel.Basic, validFrom: currentTime.AddDays(1), validTo: currentTime.AddDays(2));
        if (day == 16)
            ticket = NewTicket(visitor, AccessLevel.Basic, validFrom: currentTime.AddDays(-1), validTo: currentTime);
        Setup(visitor, ticket, NewZone());

        var result = await sut.ExecuteAsync(NewRequest(currentTime: new DateTime(year, month, day, 10, 0, 0)));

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

    [Test]
    public async Task ExecuteAsync_WhenZoneIsClosed_DeniesAccess()
    {
        var visitor = NewVisitor();
        Setup(visitor, NewTicket(visitor, AccessLevel.Basic), NewZone());

        var result = await sut.ExecuteAsync(NewRequest(currentTime: currentTime.Date.AddHours(20)));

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
        int zoneId = 1,
        DateTime? currentTime = null) => new()
    {
        VisitorId = visitorId,
        TicketId = ticketId,
        ZoneId = zoneId,
        CurrentTime = currentTime ?? CheckAccessServiceTests.currentTime
    };

    private static Visitor NewVisitor(int id = 1, DateOnly? birthDate = null) =>
        new(id, "Тестовый посетитель", birthDate ?? new DateOnly(1990, 1, 1));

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
            createdAt: currentTime.AddDays(-2));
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
