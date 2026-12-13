using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Domain.ValueObjects;

namespace ZOOZoo.Application.Services
{
    public sealed record CreateTicketResponse(
        int Id,
        int VisitorId,
        int TicketTypeId,
        ValidityPeriod ValidityPeriod,
        decimal Price,
        DateTime CreatedAt);
}
