using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Domain.Domain.Enums;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Application.Services
{
    public sealed class FeedAnimalService
    {
        private readonly IAnimalRepository animalRepository;
        private readonly IEmployeeRepository employeeRepository;
        private readonly IFoodRepository foodRepository;

        public FeedAnimalService(
            IAnimalRepository animalRepository,
            IEmployeeRepository employeeRepository,
            IFoodRepository foodRepository)
        {
            this.animalRepository = animalRepository;
            this.employeeRepository = employeeRepository;
            this.foodRepository = foodRepository;
        }

        public async Task<Result<FeedAnimalResponse>> ExecuteAsync(FeedAnimalRequest request)
        {
            if (request is null)
            {
                return Result<FeedAnimalResponse>.Failure(
                    ApplicationError.ValidationError("Feeding.NullRequest", "Запрос не может быть пустым."));
            }

            if (request.AnimalId <= 0 || request.EmployeeId <= 0 || request.FoodId <= 0)
            {
                return Result<FeedAnimalResponse>.Failure(
                    ApplicationError.ValidationError(
                        "Feeding.InvalidId",
                        "ID животного, сотрудника и корма должны быть положительными."));
            }

            var animal = await animalRepository.GetByIdAsync(request.AnimalId);
            if (animal is null)
            {
                return Result<FeedAnimalResponse>.Failure(
                    ApplicationError.NotFound("Animal.NotFound", $"Животное с ID {request.AnimalId} не найдено."));
            }

            var employee = await employeeRepository.GetByIdAsync(request.EmployeeId);
            if (employee is null)
            {
                return Result<FeedAnimalResponse>.Failure(
                    ApplicationError.NotFound("Employee.NotFound", $"Сотрудник с ID {request.EmployeeId} не найден."));
            }

            var food = await foodRepository.GetByIdAsync(request.FoodId);
            if (food is null)
            {
                return Result<FeedAnimalResponse>.Failure(
                    ApplicationError.NotFound("Food.NotFound", $"Корм с ID {request.FoodId} не найден."));
            }

            if (!employee.IsAvailable)
            {
                return Result<FeedAnimalResponse>.Failure(
                    ApplicationError.BusinessRuleViolation(
                        "Employee.Unavailable",
                        "Сотрудник недоступен для выполнения операций."));
            }

            if (!employee.CanPerform(EmployeeOperation.Feed))
            {
                return Result<FeedAnimalResponse>.Failure(
                    ApplicationError.BusinessRuleViolation(
                        "Employee.ForbiddenOperation",
                        "Роль сотрудника не позволяет кормить животных."));
            }

            if (!food.IsAvailable)
            {
                return Result<FeedAnimalResponse>.Failure(
                    ApplicationError.BusinessRuleViolation(
                        "Food.Unavailable",
                        $"Корм '{food.Name}' недоступен для использования."));
            }

            if (!IsFoodCompatible(animal.DietType, food.FoodCategory))
            {
                return Result<FeedAnimalResponse>.Failure(
                    ApplicationError.BusinessRuleViolation(
                        "Food.IncompatibleDiet",
                        $"Корм категории '{food.FoodCategory}' не подходит для рациона '{animal.DietType}'."));
            }

            try
            {
                animal.Feed(animal.DietType, request.CurrentTime);
            }
            catch (InvalidOperationException ex)
            {
                return Result<FeedAnimalResponse>.Failure(
                    ApplicationError.BusinessRuleViolation("Animal.FeedingRejected", ex.Message));
            }

            await animalRepository.UpdateAsync(animal);
            await animalRepository.SaveChangesAsync();

            return Result<FeedAnimalResponse>.Success(
                new FeedAnimalResponse(animal.Id, animal.LastFedAt!.Value));
        }

        private static bool IsFoodCompatible(FoodType dietType, FoodCategory category) =>
            dietType switch
            {
                FoodType.Carnivore => category is FoodCategory.Meat or FoodCategory.Fish,
                FoodType.Herbivore => category is FoodCategory.Vegetables or FoodCategory.Fruits or FoodCategory.Grains,
                FoodType.Omnivore => Enum.IsDefined(category),
                _ => false
            };
    }
}