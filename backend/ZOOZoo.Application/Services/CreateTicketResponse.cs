using System;
using System.Collections.Generic;
using System.Text;

namespace ZOOZoo.Application.Services
{
    public sealed record CreateTicketResponse(
        int Id,
        int VisitorId,
        int TicketTypeId,
        DateTime ValidFrom,
        DateTime ValidTo,
        decimal Price,
        DateTime CreatedAt);
}
