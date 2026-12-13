using System;
using System.Collections.Generic;
using System.Text;

namespace ZOOZoo.Application.Services
{
    public sealed record CreateTicketRequest
    {
        public required int VisitorId { get; init; }
        public required int TicketTypeId { get; init; }
        public required DateTime ValidFrom { get; init; }
        public required DateTime ValidTo { get; init; }
    }
}
