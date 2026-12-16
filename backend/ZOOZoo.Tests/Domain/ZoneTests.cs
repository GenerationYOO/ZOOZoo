using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;
using ZOOZoo.Domain.ValueObjects;

namespace ZOOZoo.Tests.Domain;

public class ZoneTests
{
    private static Zone CreateZone(int startHour, int endHour, bool isAvailable = true) => new(
        1, "Саванна", AccessPolicy.Open, InteractionPolicy.Allowed, AccessLevel.Basic, 1,
        new OpeningHours(new TimeOnly(startHour, 0), new TimeOnly(endHour, 0)), isAvailable);

    [TestCase(8, 59, false)]
    [TestCase(9, 0, true)]
    [TestCase(12, 0, true)]
    [TestCase(17, 59, true)]
    [TestCase(18, 0, false)]
    [TestCase(18, 1, false)]
    public void IsOpenAt_DaySchedule_IncludesOpeningAndExcludesClosing(int hour, int minute, bool expected)
    {
        var zone = CreateZone(9, 18);

        Assert.That(zone.IsOpenAt(new TimeOnly(hour, minute)), Is.EqualTo(expected));
    }

    [TestCase(22, true)]
    [TestCase(23, true)]
    [TestCase(0, true)]
    [TestCase(1, true)]
    [TestCase(2, false)]
    [TestCase(12, false)]
    public void IsOpenAt_OvernightSchedule_ReturnsExpectedResult(int hour, bool expected)
    {
        var zone = CreateZone(22, 2);

        Assert.That(zone.IsOpenAt(new TimeOnly(hour, 0)), Is.EqualTo(expected));
    }

    [Test]
    public void IsOpenAt_UnavailableDuringOpeningHours_ReturnsFalse()
    {
        var zone = CreateZone(9, 18, isAvailable: false);

        Assert.That(zone.IsOpenAt(new TimeOnly(12, 0)), Is.False);
    }

    [Test]
    public void IsOpenAt_EqualOpeningAndClosingTimes_ReturnsFalse()
    {
        var zone = CreateZone(9, 9);

        Assert.That(zone.IsOpenAt(new TimeOnly(9, 0)), Is.False);
    }
}
