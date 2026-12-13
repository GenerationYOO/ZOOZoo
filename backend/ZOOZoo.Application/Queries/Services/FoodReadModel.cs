using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Domain.Enums;

namespace ZOOZoo.Application.Queries.Services
{
    public sealed record FoodReadModel(
        int Id,
        string Name,
        string? Description,
        FoodCategory FoodCategory,
        FoodUnit FoodUnit,
        IReadOnlyList<string> Vitamins,
        bool IsAvailable);
}
