using Moq;
using NUnit.Framework;
using ZOOZoo.Application.Abstractions;
using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Services;
using ZOOZoo.Domain.Domain.Enums;
using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Tests;

public class CreateTicketServiceTests
{
    private static readonly DateTime currentTime = new(2026, 6, 15, 12, 0, 0);
    private Mock<IClock> clock = null!;
    private Mock<IVisitorRepository> visitors = null!;
    private Mock<ITicketTypeRepository> ticketTypes = null!;
    private Mock<ITicketRepository> tickets = null!;
    private CreateTicketService sut = null!;

    [SetUp]
    public void SetUp()
    {
        clock = new Mock<IClock>();
        clock.SetupGet(value => value.Now).Returns(currentTime);
        visitors = new Mock<IVisitorRepository>();
        ticketTypes = new Mock<ITicketTypeRepository>();
        tickets = new Mock<ITicketRepository>();
        sut = new CreateTicketService(visitors.Object, ticketTypes.Object, tickets.Object, clock.Object);
    }

    private static Visitor NewVisitor(int id = 1) =>
        new(id, "Иван", new DateOnly(1990, 5, 15), DateOnly.FromDateTime(currentTime));

    private static TicketType NewTicketType(int id, decimal basePrice, PricingStrategy strategy) =>
        TicketType.Create(id, "STD", "Стандарт", basePrice, AccessLevel.Standard, strategy);

    private static CreateTicketRequest ValidRequest() => new()
    {
        VisitorId = 1,
        TicketTypeId = 1,
        ValidFrom = currentTime.Date.AddDays(1),
        ValidTo = currentTime.Date.AddDays(31)
    };

    [Test]
    public async Task Execute_VisitorNotFound_ReturnsNotFound()
    {
        visitors.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Visitor?)null);

        var result = await sut.ExecuteAsync(ValidRequest());

        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
        Assert.That(result.Error.Code, Is.EqualTo("Visitor.NotFound"));
        tickets.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task Execute_TicketTypeNotFound_ReturnsNotFound()
    {
        visitors.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(NewVisitor());
        ticketTypes.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((TicketType?)null);

        var result = await sut.ExecuteAsync(ValidRequest());

        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
        Assert.That(result.Error.Code, Is.EqualTo("TicketType.NotFound"));
        tickets.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task Execute_InvalidPeriod_ReturnsValidationError()
    {
        visitors.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(NewVisitor());
        ticketTypes.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(NewTicketType(1, 100m, PricingStrategy.Fixed));

        var request = ValidRequest() with
        {
            ValidFrom = currentTime.Date.AddDays(31),
            ValidTo = currentTime.Date.AddDays(1)
        };

        var result = await sut.ExecuteAsync(request);

        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.ValidationError));
        Assert.That(result.Error.Code, Is.EqualTo("Ticket.InvalidPeriod"));
        tickets.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task Execute_FixedStrategy_ReturnsBasePrice()
    {
        visitors.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(NewVisitor());
        ticketTypes.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(NewTicketType(1, 100m, PricingStrategy.Fixed));

        var result = await sut.ExecuteAsync(ValidRequest());

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value!.Price, Is.EqualTo(100m));
        tickets.Verify(r => r.AddAsync(It.IsAny<Ticket>()), Times.Once);
        tickets.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task Execute_DynamicStrategy_ReturnsConfigurationError()
    {
        visitors.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(NewVisitor());
        ticketTypes.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(NewTicketType(1, 100m, PricingStrategy.Dynamic));

        var result = await sut.ExecuteAsync(ValidRequest());

        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.ConfigurationError));
        Assert.That(result.Error.Code, Is.EqualTo("PricingStrategy.NotSupported"));
        tickets.Verify(r => r.SaveChangesAsync(), Times.Never);
    }
}
