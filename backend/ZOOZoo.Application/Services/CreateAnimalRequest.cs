using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Application.Services
{
    public sealed record CreateAnimalRequest
    {
        public required string Name { get; init; }
        public required int SpeciesId { get; init; }
        public required int ZoneId { get; init; }
        public required HealthStatus HealthStatus { get; init; }
        public required bool InteractionAllowed { get; init; }
        public required FoodType DietType { get; init; }
        public required TimeOnly FeedingFrom { get; init; }
        public required TimeOnly FeedingTo { get; init; }
    }
}