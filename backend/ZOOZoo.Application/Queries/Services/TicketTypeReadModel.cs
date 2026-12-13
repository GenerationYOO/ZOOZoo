using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Application.Queries.Services
{
    public sealed record TicketTypeReadModel(
        int Id,
        string Name,
        decimal BasePrice,
        AccessLevel AccessLevel,
        TimeSpan Duration);
}