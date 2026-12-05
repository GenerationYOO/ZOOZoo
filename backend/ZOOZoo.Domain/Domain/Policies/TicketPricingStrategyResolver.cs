using ZOOZoo.Domain.Domain.Enums;
using ZOOZoo.Domain.Domain.Policies;

namespace ZOOZoo.Domain.Policies
{
    public static class TicketPricingStrategyResolver
    {
        public static ITicketPricingStrategy Resolve(PricingStrategy strategy) =>
            strategy switch
            {
                PricingStrategy.Fixed => new FixedTicketPricingStrategy(),
                PricingStrategy.AgeBased => new AgeBasedTicketPricingStrategy(),
                PricingStrategy.Dynamic => throw new NotSupportedException(
                    "Динамическое ценообразование пока не реализовано."),
                _ => throw new ArgumentOutOfRangeException(nameof(strategy), strategy, "Неизвестная стратегия.")
            };
    }
}