namespace ZOOZoo.Application.Services
{
    /// <summary>Данные для проверки доступа посетителя в зону.</summary>
    public sealed record CheckAccessRequest
    {
        /// <summary>Обязательный идентификатор посетителя.</summary>
        public required int VisitorId { get; set; }

        /// <summary>Обязательный идентификатор билета посетителя.</summary>
        public required int TicketId { get; set; }

        /// <summary>Обязательный идентификатор зоны.</summary>
        public required int ZoneId { get; set; }
    }
}
