using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Domain.Enums;
using ZOOZoo.Domain.Policies;

namespace ZOOZoo.Application.Services
{
    public sealed class CheckInteractionService
    {
        private readonly CheckAccessService checkAccessService;
        private readonly IZoneRepository zoneRepository;
        private readonly IAnimalRepository animalRepository;

        public CheckInteractionService(
            CheckAccessService checkAccessService,
            IZoneRepository zoneRepository,
            IAnimalRepository animalRepository)
        {
            this.checkAccessService = checkAccessService;
            this.zoneRepository = zoneRepository;
            this.animalRepository = animalRepository;
        }

        public async Task<Result<CheckInteractionResponse>> ExecuteAsync(CheckInteractionRequest request)
        {
            if (request is null)
            {
                return Result<CheckInteractionResponse>.Failure(
                    ApplicationError.ValidationError("Interaction.NullRequest", "Запрос не может быть пустым."));
            }

            if (request.VisitorId <= 0 || request.TicketId <= 0 || request.AnimalId <= 0)
            {
                return Result<CheckInteractionResponse>.Failure(
                    ApplicationError.ValidationError(
                        "Interaction.InvalidId",
                        "ID посетителя, билета и животного должны быть положительными."));
            }

            var animal = await animalRepository.GetByIdAsync(request.AnimalId);
            if (animal is null)
                return Denied("Животное не найдено.");

            var zone = await zoneRepository.GetByIdAsync(animal.ZoneId);
            if (zone is null)
                return Denied("Зона животного не найдена.");

            var accessResult = await checkAccessService.ExecuteAsync(new CheckAccessRequest
            {
                VisitorId = request.VisitorId,
                TicketId = request.TicketId,
                ZoneId = animal.ZoneId,
                CurrentTime = request.CurrentTime
            });

            if (accessResult.IsFailure)
                return Result<CheckInteractionResponse>.Failure(accessResult.Error!);

            if (!accessResult.Value.IsAllowed)
                return Denied(accessResult.Value.DenialReason ?? "Доступ в зону запрещён.");

            if (!animal.InteractionAllowed)
                return Denied("Контакт с данным животным запрещён.");

            if (animal.HealthStatus != HealthStatus.Healthy)
                return Denied("Животное сейчас нездорово, взаимодействие запрещено.");

            if (!AnimalInteractionPolicyResolver.IsAllowed(zone))
                return Denied("Политика взаимодействия зоны запрещает контакт с животными.");

            return Result<CheckInteractionResponse>.Success(new CheckInteractionResponse(true, null));
        }

        private static Result<CheckInteractionResponse> Denied(string reason) =>
            Result<CheckInteractionResponse>.Success(new CheckInteractionResponse(false, reason));
    }
}