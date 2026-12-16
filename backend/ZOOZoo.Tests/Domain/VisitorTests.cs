using ZOOZoo.Domain.Entities;

namespace ZOOZoo.Tests.Domain;

public class VisitorTests
{
    [TestCase(2000, 5, 15, 0)]
    [TestCase(2026, 4, 20, 25)]
    [TestCase(2026, 5, 14, 25)]
    [TestCase(2026, 5, 15, 26)]
    [TestCase(2026, 5, 16, 26)]
    [TestCase(2026, 6, 1, 26)]
    public void GetAgeAt_ValidDate_ReturnsFullYears(int year, int month, int day, int expectedAge)
    {
        var visitor = new Visitor(1, "Иван", new DateOnly(2000, 5, 15), new DateOnly(2026, 6, 1));

        var age = visitor.GetAgeAt(new DateOnly(year, month, day));

        Assert.That(age, Is.EqualTo(expectedAge));
    }

    [TestCase(2023, 27, 22)]
    [TestCase(2023, 28, 23)]
    [TestCase(2024, 28, 23)]
    [TestCase(2024, 29, 24)]
    public void GetAgeAt_BornOnFebruary29_ReturnsFullYears(int year, int day, int expectedAge)
    {
        var visitor = new Visitor(1, "Анна", new DateOnly(2000, 2, 29), new DateOnly(2024, 3, 1));

        var age = visitor.GetAgeAt(new DateOnly(year, 2, day));

        Assert.That(age, Is.EqualTo(expectedAge));
    }

    [Test]
    public void GetAgeAt_BeforeBirth_ThrowsArgumentOutOfRangeException()
    {
        var birthDate = new DateOnly(2000, 5, 15);
        var visitor = new Visitor(1, "Иван", birthDate, new DateOnly(2026, 5, 15));

        Assert.Throws<ArgumentOutOfRangeException>(() => visitor.GetAgeAt(birthDate.AddDays(-1)));
    }
}
