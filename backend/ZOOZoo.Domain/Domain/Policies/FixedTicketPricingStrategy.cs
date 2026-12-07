using System;
using System.Collections.Generic;
using System.Text;

namespace ZOOZoo.Domain.Domain.Policies
{
    public sealed class FixedTicketPricingStrategy : ITicketPricingStrategy
    {
        public decimal CalculatePrice(decimal basePrice, int visitorAge)
        {
            ValidateInput(basePrice, visitorAge);
            return basePrice;
        }

        private static void ValidateInput(decimal basePrice, int visitorAge)
        {
            if (basePrice < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(basePrice), "Базовая цена не может быть отрицательной.");
            }
            if(visitorAge < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(visitorAge), "Возраст посетителя не может быть отрицательным.");
            }
        }
    }
}
