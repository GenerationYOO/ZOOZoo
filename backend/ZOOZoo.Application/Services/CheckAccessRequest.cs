namespace ZOOZoo.Application.Services
{
    public sealed record CheckAccessRequest
    {
        public int VisitorId { get; set; }
        public int TicketId { get; set; }
        public int ZoneId { get; set; }
        public DateTime CurrentTime { get; set; }
    }
}
