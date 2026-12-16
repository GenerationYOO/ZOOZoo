using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;
using ZOOZoo.Domain.ValueObjects;

namespace ZOOZoo.Tests.Domain;

public class AnimalTests
{
    private static Animal CreateAnimal(
        HealthStatus healthStatus = HealthStatus.Healthy,
        bool interactionAllowed = true,
        FeedingWindow? feedingWindow = null) => new(
            1, "Лев", 1, 1, healthStatus, interactionAllowed, FoodType.Carnivore,
            feedingWindow ?? new FeedingWindow(new TimeOnly(10, 0), new TimeOnly(12, 0)));

    private static Zone CreateZone(int id) => new(
        id, "Саванна", AccessPolicy.Open, InteractionPolicy.Allowed, AccessLevel.Basic,
        1, new OpeningHours(new TimeOnly(9, 0), new TimeOnly(18, 0)), true);

    [Test]
    public void MoveToZone_NewZone_UpdatesZoneAndId()
    {
        var animal = CreateAnimal();
        var zone = CreateZone(2);

        animal.MoveToZone(zone);

        Assert.That(animal.ZoneId, Is.EqualTo(zone.Id));
        Assert.That(animal.Zone, Is.SameAs(zone));
    }

    [Test]
    public void MoveToZone_SameZoneId_ThrowsAndKeepsCurrentZone()
    {
        var animal = CreateAnimal();
        var currentZone = CreateZone(2);
        animal.MoveToZone(currentZone);

        Assert.Throws<InvalidOperationException>(() => animal.MoveToZone(CreateZone(2)));
        Assert.That(animal.Zone, Is.SameAs(currentZone));
        Assert.That(animal.ZoneId, Is.EqualTo(2));
    }

    [Test]
    public void MoveToZone_ZeroZoneId_ThrowsAndKeepsZoneId()
    {
        var animal = CreateAnimal();
        var zone = CreateZone(0);

        Assert.Throws<ArgumentOutOfRangeException>(() => animal.MoveToZone(zone));
        Assert.That(animal.ZoneId, Is.EqualTo(1));
    }

    [Test]
    public void MoveToZone_NullZone_ThrowsAndKeepsZoneId()
    {
        var animal = CreateAnimal();

        Assert.Throws<ArgumentNullException>(() => animal.MoveToZone(null!));
        Assert.That(animal.ZoneId, Is.EqualTo(1));
    }

    [TestCase(HealthStatus.Healthy, true, true)]
    [TestCase(HealthStatus.Healthy, false, false)]
    [TestCase(HealthStatus.Sick, true, false)]
    [TestCase(HealthStatus.Sick, false, false)]
    public void CanInteract_HealthAndPermission_ReturnsExpectedResult(
        HealthStatus healthStatus, bool interactionAllowed, bool expected)
    {
        var animal = CreateAnimal(healthStatus, interactionAllowed);

        Assert.That(animal.CanInteract, Is.EqualTo(expected));
    }

    [TestCase(10)]
    [TestCase(11)]
    [TestCase(12)]
    public void Feed_WithinWindowIncludingBothBounds_SetsLastFedAt(int hour)
    {
        var animal = CreateAnimal();
        var time = new DateTime(2026, 5, 15, hour, 0, 0);

        animal.Feed(FoodType.Carnivore, time);

        Assert.That(animal.LastFedAt, Is.EqualTo(time));
    }

    [TestCase(9, 59, 59)]
    [TestCase(12, 0, 1)]
    public void Feed_OutsideWindow_ThrowsAndKeepsLastFedAtEmpty(int hour, int minute, int second)
    {
        var animal = CreateAnimal();
        var time = new DateTime(2026, 5, 15, hour, minute, second);

        Assert.Throws<InvalidOperationException>(() => animal.Feed(FoodType.Carnivore, time));
        Assert.That(animal.LastFedAt, Is.Null);
    }

    [Test]
    public void Feed_WrongDiet_ThrowsAndKeepsLastFedAtEmpty()
    {
        var animal = CreateAnimal();
        var time = new DateTime(2026, 5, 15, 11, 0, 0);

        Assert.Throws<InvalidOperationException>(() => animal.Feed(FoodType.Herbivore, time));
        Assert.That(animal.LastFedAt, Is.Null);
    }

    [Test]
    public void Feed_UnknownFoodType_ThrowsAndKeepsLastFedAtEmpty()
    {
        var animal = CreateAnimal();
        var time = new DateTime(2026, 5, 15, 11, 0, 0);

        Assert.Throws<ArgumentOutOfRangeException>(() => animal.Feed((FoodType)(-1), time));
        Assert.That(animal.LastFedAt, Is.Null);
    }

    [Test]
    public void Feed_TwiceInSameWindow_ThrowsAndKeepsFirstFeedingTime()
    {
        var animal = CreateAnimal();
        var first = new DateTime(2026, 5, 15, 10, 0, 0);
        animal.Feed(FoodType.Carnivore, first);

        Assert.Throws<InvalidOperationException>(() => animal.Feed(FoodType.Carnivore, first.AddHours(1)));
        Assert.That(animal.LastFedAt, Is.EqualTo(first));
    }

    [Test]
    public void Feed_AfterMidnightInSameWindow_RejectsSecondFeeding()
    {
        var window = new FeedingWindow(new TimeOnly(22, 0), new TimeOnly(2, 0));
        var animal = CreateAnimal(feedingWindow: window);
        var first = new DateTime(2026, 5, 15, 23, 0, 0);
        animal.Feed(FoodType.Carnivore, first);

        var second = new DateTime(2026, 5, 16, 1, 0, 0);
        Assert.Throws<InvalidOperationException>(() => animal.Feed(FoodType.Carnivore, second));
        Assert.That(animal.LastFedAt, Is.EqualTo(first));
    }

    [Test]
    public void Feed_NextWindowOnSameCalendarDay_AllowsFeeding()
    {
        var window = new FeedingWindow(new TimeOnly(22, 0), new TimeOnly(2, 0));
        var animal = CreateAnimal(feedingWindow: window);
        var morning = new DateTime(2026, 5, 16, 1, 0, 0);
        var evening = new DateTime(2026, 5, 16, 22, 0, 0);
        animal.Feed(FoodType.Carnivore, morning);

        animal.Feed(FoodType.Carnivore, evening);

        Assert.That(animal.LastFedAt, Is.EqualTo(evening));
    }
}
