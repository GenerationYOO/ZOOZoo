using System;
using System.Collections.Generic;
using System.Text;

namespace ZOOZoo.Domain.Domain.Policies
{
    public sealed class AgeBasedTicketPricingStrategy : ITicketPricingStrategy
    {
        private const int FreeAdmissionAgeLimit = 3;
        private const int ChildDiscountAgeLimit = 18;
        private const decimal ChildPriceMultiplier = 0.5m;

        public decimal CalculatePrice(decimal basePrice, int visitorAge)
        {
            if (basePrice < 0)
                throw new ArgumentOutOfRangeException(nameof(basePrice), "Базовая стоимость не может быть отрицательной.");

            if (visitorAge < 0)
                throw new ArgumentOutOfRangeException(nameof(visitorAge), "Возраст посетителя не может быть отрицательным.");

            if (visitorAge < FreeAdmissionAgeLimit)
                return 0m;

            if (visitorAge < ChildDiscountAgeLimit)
                return basePrice * ChildPriceMultiplier;

            return basePrice;
        }
    }
}
