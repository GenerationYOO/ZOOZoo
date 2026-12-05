using ZOOZoo.Domain.Domain.Enums;
using ZOOZoo.Domain.Domain.SharedCode;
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

        public static TicketType Create(int id, string code, string name,
            decimal basePrice, AccessLevel accessLevel,
            PricingStrategy pricingStrategyCode) 
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id), "Идентификатор должен быть положительным!");
            if (basePrice < 0)
                throw new ArgumentOutOfRangeException(nameof(basePrice), "Цена билета должна быть неотрицательной!");
            ValidationEnum<AccessLevel>.ValidateEnum(accessLevel, nameof(accessLevel));
            ValidationEnum<PricingStrategy>.ValidateEnum(pricingStrategyCode, nameof(pricingStrategyCode));
            var verifiedInputData = new List<string>
            {
                name, code
            };

            name = name.Trim();
            code = code.Trim();

            foreach (var checkedElement in verifiedInputData)
                ArgumentException.ThrowIfNullOrWhiteSpace(checkedElement);

            return new TicketType(id, code, name, basePrice, accessLevel, pricingStrategyCode);        
        }

        

        public void ChangeBasePrice(decimal newPrice)
        {
            if (newPrice < 0)
                throw new ArgumentOutOfRangeException(nameof(newPrice), "Цена билета должна быть неотрицательной!");
            BasePrice = newPrice;
        }
    }
}