using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Services;
using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.ValueObjects;

public sealed class CreateAnimalService
{
    private readonly IAnimalRepository animalRepository;
    private readonly ISpeciesRepository speciesRepository;
    private readonly IZoneRepository zoneRepository;

    public CreateAnimalService(
        IAnimalRepository animalRepository,
        ISpeciesRepository speciesRepository,
        IZoneRepository zoneRepository)
    {
        this.animalRepository = animalRepository;
        this.speciesRepository = speciesRepository;
        this.zoneRepository = zoneRepository;
    }

    public async Task<Result<int>> ExecuteAsync(
        CreateAnimalRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationError = Validate(request);
        if (validationError is not null)
            return Result<int>.Failure(validationError);

        if (!await speciesRepository.ExistsAsync(request.SpeciesId, cancellationToken))
            return Result<int>.Failure(
                ApplicationError.NotFound("Species.NotFound", $"Вид с ID {request.SpeciesId} не найден."));

        if (!await zoneRepository.ExistsAsync(request.ZoneId, cancellationToken))
            return Result<int>.Failure(
                ApplicationError.NotFound("Zone.NotFound", $"Зона с ID {request.ZoneId} не найдена."));

        var feedingWindow = new FeedingWindow(request.FeedingFrom, request.FeedingTo);

        var animal = new Animal(
            id: 0,
            name: request.Name.Trim(),
            speciesId: request.SpeciesId,
            zoneId: request.ZoneId,
            healthStatus: request.HealthStatus,
            interactionAllowed: request.InteractionAllowed,
            dietType: request.DietType,
            feedingWindow: feedingWindow);

        await animalRepository.AddAsync(animal, cancellationToken);
        await animalRepository.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(animal.Id);
    }

    private static ApplicationError? Validate(CreateAnimalRequest request)
    {
        if (request is null)
            return ApplicationError.ValidationError("Animal.NullRequest", "Запрос не может быть пустым.");

        if (string.IsNullOrWhiteSpace(request.Name))
            return ApplicationError.ValidationError("Animal.EmptyName", "Имя животного не может быть пустым.");

        if (request.SpeciesId <= 0)
            return ApplicationError.ValidationError("Animal.InvalidSpeciesId", "Некорректный ID вида.");

        if (request.ZoneId <= 0)
            return ApplicationError.ValidationError("Animal.InvalidZoneId", "Некорректный ID зоны.");

        if (!Enum.IsDefined(request.HealthStatus))
            return ApplicationError.ValidationError("Animal.InvalidHealthStatus", "Неизвестный статус здоровья.");

        if (!Enum.IsDefined(request.DietType))
            return ApplicationError.ValidationError("Animal.InvalidDietType", "Неизвестный тип питания.");

        if (request.FeedingFrom == request.FeedingTo)
            return ApplicationError.ValidationError("Animal.InvalidFeedingWindow", "Начало и конец кормления не должны совпадать.");

        return null;
    }
}
