using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Domain.Enums;

namespace ZOOZoo.Application.Queries.Services
{
    /// <summary>Необязательные фильтры списка кормов.</summary>
    /// <param name="SearchName">Фильтр по части названия корма.</param>
    /// <param name="Category">Фильтр по категории корма.</param>
    /// <param name="IsAvailable">Фильтр по доступности корма.</param>
    public sealed record GetFoodsQuery(
        string? SearchName = null,
        FoodCategory? Category = null,
        bool? IsAvailable = null);
}
