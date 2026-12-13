namespace ZOOZoo.Domain.Entities
{
    public class Ticket
    {
        public int Id { get; init; }
        public int VisitorId => Visitor.Id;
        public int TicketTypeId => TicketType.Id;
        public DateTime ValidFrom { get; private set; }
        public DateTime ValidTo { get; private set; }
        public decimal Price { get; init; }
        public DateTime CreatedAt { get; private set; }

        public Visitor Visitor { get; private set; }
        public TicketType TicketType { get; private set; }
        private Ticket( int id,
            Visitor visitor, TicketType ticketType,
            DateTime validFrom, DateTime validTo,
            decimal price, DateTime createdAt) 
        {
            Id = id;
            Visitor = visitor;
            TicketType = ticketType;
            ValidFrom = validFrom;
            ValidTo = validTo;
            Price = price;
            CreatedAt = createdAt;
        }

        public static Ticket Create( int id,
            Visitor visitor, TicketType ticketType,
            DateTime validFrom, DateTime validTo,
            decimal price, DateTime createdAt, DateTime currentTime)
        {
            if (visitor == null)
                throw new ArgumentNullException(nameof(visitor), "Пользователь неизвестен!");
            if (ticketType == null)
                throw new ArgumentNullException(nameof(ticketType), "Тип билета неизвестен!");
            if (id < 0)
                throw new ArgumentOutOfRangeException(nameof(id), "ID не может быть отрицательным.");
            if (createdAt > currentTime)
            {
                throw new ArgumentOutOfRangeException(nameof(createdAt), createdAt,
                "Дата создания не может быть в будущем!");
            }
            if (validFrom >= validTo)
                throw new ArgumentOutOfRangeException(nameof(validTo), validTo,
                "Дата окончания действия билета должна быть позже даты начала действия!");
            if (price < 0)
            { 
                throw new ArgumentOutOfRangeException(nameof(price),
                "Цена билета должна быть неотрицательной!");
            }
            if (validTo <= createdAt)
                throw new ArgumentOutOfRangeException(nameof(validTo), validTo,
                "Дата окончания действия билета не может быть меньшей или равной даты создания!");

            return new Ticket(id, visitor, ticketType,
                validFrom, validTo, price, createdAt);
        }

        public bool IsValidAt(DateTime currentTime) => currentTime <= ValidTo && currentTime >= ValidFrom;
        public bool BelongsTo(int visitorId) => VisitorId == visitorId;
    }
}
