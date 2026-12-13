using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Domain.Enums;

namespace ZOOZoo.Application.Queries.Services
{
    public sealed record GetFoodsQuery(
        string? SearchName = null,
        FoodCategory? Category = null,
        bool? IsAvailable = null);
}
