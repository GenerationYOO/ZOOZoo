using ZOOZoo.Domain.Domain.Enums;
using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Tests.Domain;

public class TicketTests
{
    private static readonly DateTime ValidFrom = new(2026, 5, 15, 9, 0, 0);
    private static readonly DateTime ValidTo = new(2026, 5, 15, 18, 0, 0);

    private static Ticket CreateTicket()
    {
        var createdAt = ValidFrom.AddHours(-1);
        var visitor = new Visitor(7, "Анна", new DateOnly(2000, 3, 1), DateOnly.FromDateTime(createdAt));
        var type = TicketType.Create(2, "BASIC", "Обычный", 500m, AccessLevel.Basic, PricingStrategy.Fixed);

        return Ticket.Create(1, visitor, type, ValidFrom, ValidTo, 500m, createdAt, createdAt);
    }

    [Test]
    public void IsValidAt_InsideValidityPeriod_ReturnsTrue()
    {
        var ticket = CreateTicket();

        Assert.That(ticket.IsValidAt(ValidFrom.AddHours(1)), Is.True);
    }

    [Test]
    public void IsValidAt_Start_IncludesFirstTick()
    {
        var ticket = CreateTicket();

        Assert.That(ticket.IsValidAt(ValidFrom.AddTicks(-1)), Is.False);
        Assert.That(ticket.IsValidAt(ValidFrom), Is.True);
    }

    [Test]
    public void IsValidAt_End_IncludesLastTick()
    {
        var ticket = CreateTicket();

        Assert.That(ticket.IsValidAt(ValidTo), Is.True);
        Assert.That(ticket.IsValidAt(ValidTo.AddTicks(1)), Is.False);
    }

    [TestCase(7, true)]
    [TestCase(1, false)]
    [TestCase(0, false)]
    public void BelongsTo_VisitorId_ReturnsTrueOnlyForOwner(int visitorId, bool expected)
    {
        var ticket = CreateTicket();

        Assert.That(ticket.BelongsTo(visitorId), Is.EqualTo(expected));
    }
}
