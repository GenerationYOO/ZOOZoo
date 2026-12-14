using System;
using System.Collections.Generic;
using System.Text;

namespace ZOOZoo.Application.Services
{
    /// <summary>Данные для создания билета.</summary>
    public sealed record CreateTicketRequest
    {
        /// <summary>Обязательный идентификатор посетителя.</summary>
        public required int VisitorId { get; init; }

        /// <summary>Обязательный идентификатор типа билета.</summary>
        public required int TicketTypeId { get; init; }

        /// <summary>Обязательные дата и время начала действия билета.</summary>
        public required DateTime ValidFrom { get; init; }

        /// <summary>Обязательные дата и время окончания действия билета.</summary>
        public required DateTime ValidTo { get; init; }
    }
}
