using ZOOZoo.Domain.Domain.Enums;
using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Tests.Domain;

public class TicketTypeTests
{
    private static TicketType CreateTicketType() =>
        TicketType.Create(1, "BASIC", "Обычный", 500m, AccessLevel.Basic, PricingStrategy.Fixed);

    [Test]
    public void ChangeBasePrice_PositivePrice_SavesExactAmount()
    {
        var type = CreateTicketType();

        type.ChangeBasePrice(625.50m);

        Assert.That(type.BasePrice, Is.EqualTo(625.50m));
    }

    [Test]
    public void ChangeBasePrice_Zero_AllowsFreeAdmission()
    {
        var type = CreateTicketType();

        type.ChangeBasePrice(0m);

        Assert.That(type.BasePrice, Is.Zero);
    }

    [Test]
    public void ChangeBasePrice_NegativePrice_ThrowsAndKeepsPreviousPrice()
    {
        var type = CreateTicketType();

        Assert.Throws<ArgumentOutOfRangeException>(() => type.ChangeBasePrice(-0.01m));
        Assert.That(type.BasePrice, Is.EqualTo(500m));
    }
}
