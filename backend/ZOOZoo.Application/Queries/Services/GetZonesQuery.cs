using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Application.Queries.Services
{
    /// <summary>Необязательные фильтры списка зон.</summary>
    /// <param name="SearchName">Фильтр по части названия зоны.</param>
    /// <param name="IsAvailable">Фильтр по доступности зоны.</param>
    /// <param name="AccessPolicy">Фильтр по политике доступа.</param>
    /// <param name="InteractionPolicy">Фильтр по политике взаимодействия.</param>
    public sealed record GetZonesQuery(
        string? SearchName = null,
        bool? IsAvailable = null,
        AccessPolicy? AccessPolicy = null,
        InteractionPolicy? InteractionPolicy = null);
}
