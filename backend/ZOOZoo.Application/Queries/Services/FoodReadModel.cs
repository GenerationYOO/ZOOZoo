using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Domain.Enums;

namespace ZOOZoo.Application.Queries.Services
{
    /// <summary>Информация о корме.</summary>
    /// <param name="Id">Идентификатор корма.</param>
    /// <param name="Name">Название корма.</param>
    /// <param name="Description">Описание корма, если оно задано.</param>
    /// <param name="FoodCategory">Категория корма.</param>
    /// <param name="FoodUnit">Единица измерения корма.</param>
    /// <param name="Vitamins">Список витаминов.</param>
    /// <param name="IsAvailable">Доступен ли корм для использования.</param>
    public sealed record FoodReadModel(
        int Id,
        string Name,
        string? Description,
        FoodCategory FoodCategory,
        FoodUnit FoodUnit,
        IReadOnlyList<string> Vitamins,
        bool IsAvailable);
}
