namespace ZOOZoo.Application.Services
{
    public sealed record FeedAnimalRequest
    {
        public required int AnimalId { get; init; }
        public required int EmployeeId { get; init; }
        public required int FoodId { get; init; }
        public required DateTime CurrentTime { get; init; }
    }
}