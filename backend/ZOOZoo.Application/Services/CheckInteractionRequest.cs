namespace ZOOZoo.Application.Services
{
    /// <summary>Данные для проверки возможности взаимодействия с животным.</summary>
    public sealed record CheckInteractionRequest
    {
        /// <summary>Обязательный идентификатор посетителя.</summary>
        public required int VisitorId { get; init; }

        /// <summary>Обязательный идентификатор билета посетителя.</summary>
        public required int TicketId { get; init; }

        /// <summary>Обязательный идентификатор животного.</summary>
        public required int AnimalId { get; init; }
    }
}