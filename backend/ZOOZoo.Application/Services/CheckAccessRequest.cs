namespace ZOOZoo.Application.Services
{
    public sealed record CheckAccessRequest
    {
        public required int VisitorId { get; set; }
        public required int TicketId { get; set; }
        public required int ZoneId { get; set; }
        public required DateTime CurrentTime { get; set; }
    }
}
