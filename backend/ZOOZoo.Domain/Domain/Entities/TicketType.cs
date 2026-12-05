using ZOOZoo.Domain.Domain.Enums;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Domain.Entities
{
    public class TicketType
    {
        public int Id { get; init; }
        public string Code { get; private set; }
        public string Name { get; private set; }
        public decimal BasePrice { get; private set; }
        public AccessLevel AccessLevel { get; private set; }
        public PricingStrategy PricingStrategyCode { get; private set; }

        private TicketType (int id, string code, string name,
            decimal basePrice, AccessLevel accessLevel,
            PricingStrategy pricingStrategyCode)
        {
            Id = id;
            Code = code;
            Name = name;
            BasePrice = basePrice;
            AccessLevel = accessLevel;
            PricingStrategyCode = pricingStrategyCode;
        }

        public TicketType Create(int id, string code, string name,
            decimal basePrice, AccessLevel accessLevel,
            PricingStrategy pricingStrategyCode) 
        {
            return new TicketType(id, code, name, basePrice, accessLevel, pricingStrategyCode);        
        }

        public void ChangeBasePrice(decimal newPrice)
        {
            if (newPrice < 0)
                throw new ArgumentException("Цена билета должна быть неотрицательной!");
            BasePrice = newPrice;
        }
    }
}