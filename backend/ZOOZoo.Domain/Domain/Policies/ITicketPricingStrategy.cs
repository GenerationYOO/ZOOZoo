using System;
using System.Collections.Generic;
using System.Text;

namespace ZOOZoo.Domain.Domain.Policies
{
    public interface ITicketPricingStrategy
    {
        decimal CalculatePrice(decimal basePrice, int visitorAge);
    }
}
