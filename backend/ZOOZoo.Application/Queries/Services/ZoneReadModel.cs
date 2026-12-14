using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Application.Queries.Services
{
    /// <summary>Информация о зоне зоопарка.</summary>
    /// <param name="Id">Идентификатор зоны.</param>
    /// <param name="Name">Название зоны.</param>
    /// <param name="Description">Описание зоны, если оно задано.</param>
    /// <param name="IsAvailable">Доступна ли зона для посещения.</param>
    /// <param name="MinVisitorAge">Минимальный возраст посетителя.</param>
    /// <param name="RequiredAccessLevel">Требуемый уровень доступа.</param>
    /// <param name="AccessPolicy">Политика доступа.</param>
    /// <param name="InteractionPolicy">Политика взаимодействия с животными.</param>
    /// <param name="OpeningFrom">Время открытия зоны.</param>
    /// <param name="OpeningTo">Время закрытия зоны.</param>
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
