using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Common.Results;

namespace ZOOZoo.Application.Services
{
    public sealed class MoveAnimalService
    {
        private readonly IAnimalRepository animalRepository;
        private readonly IZoneRepository zoneRepository;

        public MoveAnimalService(
            IAnimalRepository animalRepository,
            IZoneRepository zoneRepository)
        {
            this.animalRepository = animalRepository;
            this.zoneRepository = zoneRepository;
        }

        public async Task<Result<MoveAnimalResponse>> ExecuteAsync(
            MoveAnimalRequest request,
            CancellationToken cancellationToken = default)
        {
            if (request is null)
                return Result<MoveAnimalResponse>.Failure(
                    ApplicationError.ValidationError("Animal.NullRequest", "Запрос не может быть пустым."));

            if (request.AnimalId <= 0)
                return Result<MoveAnimalResponse>.Failure(
                    ApplicationError.ValidationError("Animal.InvalidId", "Некорректный ID животного."));

            if (request.NewZoneId <= 0)
                return Result<MoveAnimalResponse>.Failure(
                    ApplicationError.ValidationError("Zone.InvalidId", "Некорректный ID зоны."));

            var animal = await animalRepository.GetByIdAsync(request.AnimalId, cancellationToken);
            if (animal is null)
                return Result<MoveAnimalResponse>.Failure(
                    ApplicationError.NotFound("Animal.NotFound", $"Животное с ID {request.AnimalId} не найдено."));

            var newZone = await zoneRepository.GetByIdAsync(request.NewZoneId, cancellationToken);
            if (newZone is null)
                return Result<MoveAnimalResponse>.Failure(
                    ApplicationError.NotFound("Zone.NotFound", $"Зона с ID {request.NewZoneId} не найдена."));

            if (animal.ZoneId == newZone.Id)
                return Result<MoveAnimalResponse>.Failure(
                    ApplicationError.Conflict("Animal.SameZone", "Животное уже находится в этой зоне."));

            try
            {
                animal.MoveToZone(newZone);
            }
            catch (InvalidOperationException ex)
            {
                return Result<MoveAnimalResponse>.Failure(
                    ApplicationError.Conflict("Animal.SameZone", ex.Message));
            }

            await animalRepository.UpdateAsync(animal, cancellationToken);
            await animalRepository.SaveChangesAsync(cancellationToken);

            return Result<MoveAnimalResponse>.Success(
                new MoveAnimalResponse(animal.Id, animal.ZoneId));
        }
    }
}
