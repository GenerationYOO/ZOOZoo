namespace ZOOZoo.Application.Services
{
    public sealed record CheckInteractionRequest
    {
        public required int VisitorId { get; init; }
        public required int TicketId { get; init; }
        public required int AnimalId { get; init; }
    }
}