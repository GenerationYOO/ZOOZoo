using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Application.Queries.Services
{
    public sealed record GetAnimalsQuery(
        string? SearchName = null,
        int? ZoneId = null,
        int? SpeciesId = null,
        HealthStatus? HealthStatus = null,
        bool? InteractionAllowed = null);
}
