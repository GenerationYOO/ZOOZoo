using ZOOZoo.Domain.Domain.ValueObjects;
using ZOOZoo.Domain.ValueObjects;

namespace ZOOZoo.Domain.Entities
{
    public class Ticket
    {
        public int Id { get; init; }
        public int VisitorId { get; private set; }
        public int TicketTypeId { get; private set; }
        public ValidityPeriod ValidityPeriod { get; private set; } = null!;
        public decimal Price { get; init; }
        public DateTime CreatedAt { get; private set; }

        public Visitor Visitor { get; private set; } = null!;
        public TicketType TicketType { get; private set; } = null!;

        private Ticket() { }

        private Ticket(
            int id,
            Visitor visitor,
            TicketType ticketType,
            ValidityPeriod validityPeriod,
            decimal price,
            DateTime createdAt)
        {
            Id = id;
            Visitor = visitor;
            VisitorId = visitor.Id;
            TicketType = ticketType;
            TicketTypeId = ticketType.Id;
            ValidityPeriod = validityPeriod;
            Price = price;
            CreatedAt = createdAt;
        }

        public static Ticket Create(
            int id,
            Visitor visitor,
            TicketType ticketType,
            DateTime validFrom,
            DateTime validTo,
            decimal price,
            DateTime createdAt,
            DateTime currentTime)
        {
            ArgumentNullException.ThrowIfNull(visitor);
            ArgumentNullException.ThrowIfNull(ticketType);
            ArgumentOutOfRangeException.ThrowIfNegative(id);
            ArgumentOutOfRangeException.ThrowIfNegative(price);

            if (createdAt > currentTime)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(createdAt),
                    createdAt,
                    "Дата создания не может быть в будущем!");
            }

            var validityPeriod = new ValidityPeriod(validFrom, validTo);

            if (validityPeriod.ValidTo <= createdAt)
                throw new ArgumentOutOfRangeException(
                    nameof(validTo),
                    validTo,
                    "Дата окончания действия билета не может быть меньше или равна дате создания!");

            return new Ticket(id, visitor, ticketType, validityPeriod, price, createdAt);
        }

        public bool IsValidAt(DateTime currentTime) => ValidityPeriod.Contains(currentTime);
        public bool BelongsTo(int visitorId) => VisitorId == visitorId;
    }
}