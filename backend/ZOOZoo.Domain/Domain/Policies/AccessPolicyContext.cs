using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Domain.Policies;

public sealed record AccessPolicyContext(
    Zone Zone,
    Visitor Visitor,
    AccessLevel TicketAccessLevel,
    DateOnly VisitDate,
    TimeOnly VisitTime,
    bool HasAdditionalRestrictionPermission)
{
    public bool MeetsBasicRequirements()
    {
        ArgumentNullException.ThrowIfNull(Zone);
        ArgumentNullException.ThrowIfNull(Visitor);

        return Zone.IsOpenAt(VisitTime)
            && Zone.CanAcceptVisitor(Visitor, TicketAccessLevel, VisitDate);
    }
}