namespace ZOOZoo.Application.Services
{
    /// <summary>Данные для кормления животного.</summary>
    public sealed record FeedAnimalRequest
    {
        /// <summary>Обязательный идентификатор животного.</summary>
        public required int AnimalId { get; init; }

        /// <summary>Обязательный идентификатор сотрудника, выполняющего кормление.</summary>
        public required int EmployeeId { get; init; }

        /// <summary>Обязательный идентификатор корма.</summary>
        public required int FoodId { get; init; }

        /// <summary>Обязательные дата и время кормления.</summary>
        public required DateTime CurrentTime { get; init; }
    }
}