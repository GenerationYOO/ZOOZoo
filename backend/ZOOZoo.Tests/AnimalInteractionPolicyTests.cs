using System.Reflection;
using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;
using ZOOZoo.Domain.Policies;
using ZOOZoo.Domain.ValueObjects;

namespace ZOOZoo.Tests;

public class AnimalInteractionPolicyTests
{
    [Test]
    public void IsAllowed_AllowedPolicy_ReturnsTrue()
    {
        var zone = CreateZone(InteractionPolicy.Allowed);

        Assert.That(AnimalInteractionPolicyResolver.IsAllowed(zone), Is.True);
    }

    [Test]
    public void IsAllowed_ForbiddenPolicy_ReturnsFalse()
    {
        var zone = CreateZone(InteractionPolicy.Forbidden);

        Assert.That(AnimalInteractionPolicyResolver.IsAllowed(zone), Is.False);
    }

    [Test]
    public void IsAllowed_UnknownPolicy_ReturnsFalse()
    {
        var zone = CreateZone(InteractionPolicy.Allowed);
        typeof(Zone)
            .GetProperty(nameof(Zone.InteractionPolicyCode))!
            .SetValue(zone, (InteractionPolicy)999);

        Assert.That(AnimalInteractionPolicyResolver.IsAllowed(zone), Is.False);
    }

    private static Zone CreateZone(InteractionPolicy interactionPolicy) => new(
        1,
        "Тестовая зона",
        AccessPolicy.Open,
        interactionPolicy,
        AccessLevel.Basic,
        1,
        new OpeningHours(new TimeOnly(9, 0), new TimeOnly(18, 0)),
        true);
}