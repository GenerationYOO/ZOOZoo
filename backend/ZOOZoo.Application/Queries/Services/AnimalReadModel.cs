using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Application.Queries.Services
{
    public sealed record AnimalReadModel(
        int Id,
        string Name,
        int SpeciesId,
        int ZoneId,
        HealthStatus HealthStatus,
        bool InteractionAllowed,
        FoodType DietType,
        TimeOnly FeedingFrom,
        TimeOnly FeedingTo,
        DateTime? LastFedAt);
}
