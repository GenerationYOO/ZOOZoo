using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Application.Queries.Services
{
    public sealed record GetZonesQuery(
        string? SearchName = null,
        bool? IsAvailable = null,
        AccessPolicy? AccessPolicy = null,
        InteractionPolicy? InteractionPolicy = null);
}
