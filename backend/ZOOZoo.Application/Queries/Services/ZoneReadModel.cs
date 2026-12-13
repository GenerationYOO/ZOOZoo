using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Application.Queries.Services
{
    public sealed record ZoneReadModel(
        int Id,
        string Name,
        string? Description,
        bool IsAvailable,
        int MinVisitorAge,
        AccessLevel RequiredAccessLevel,
        AccessPolicy AccessPolicy,
        InteractionPolicy InteractionPolicy,
        TimeOnly OpeningFrom,
        TimeOnly OpeningTo);
}
