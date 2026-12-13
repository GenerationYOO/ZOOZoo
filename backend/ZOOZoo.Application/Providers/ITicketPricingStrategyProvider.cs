using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Domain.Domain.Enums;
using ZOOZoo.Domain.Domain.Policies;

namespace ZOOZoo.Application.Providers
{
    public interface ITicketPricingStrategyProvider
    {
        public Result<ITicketPricingStrategy> GetStrategy(PricingStrategy strategyCode);
    }
}
