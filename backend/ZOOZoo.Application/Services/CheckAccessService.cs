using ZOOZoo.Application.Abstractions;
using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Domain.Domain.Policies;
using ZOOZoo.Domain.Domain.SharedCode;
using ZOOZoo.Domain.Enums;
using ZOOZoo.Domain.Policies;

namespace ZOOZoo.Application.Services
{
    public sealed class CheckAccessService
    {
        private readonly IVisitorRepository visitorRepository;
        private readonly ITicketRepository ticketRepository;
        private readonly IZoneRepository zoneRepository;
        private readonly IClock clock;

        public CheckAccessService(
            IVisitorRepository visitorRepository,
            ITicketRepository ticketRepository,
            IZoneRepository zoneRepository,
            IClock clock)
        {
            this.visitorRepository = visitorRepository;
            this.ticketRepository = ticketRepository;
            this.zoneRepository = zoneRepository;
            this.clock = clock;
        }

        public async Task<Result<CheckAccessResponse>> ExecuteAsync(CheckAccessRequest request)
        {
            if (request is null)
                return Result<CheckAccessResponse>.Failure(
                    ApplicationError.ValidationError("Access.NullRequest", "Запрос не может быть пустым."));

            if (request.VisitorId <= 0 || request.TicketId <= 0 || request.ZoneId <= 0)
                return Result<CheckAccessResponse>.Failure(
                    ApplicationError.ValidationError(
                        "Access.InvalidId",
                        "ID посетителя, билета и зоны должны быть положительными."));

            var visitor = await visitorRepository.GetByIdAsync(request.VisitorId);
            var ticket = await ticketRepository.GetByIdAsync(request.TicketId);
            var zone = await zoneRepository.GetByIdAsync(request.ZoneId);

            if (visitor is null)
                return Denied("Посетитель не найден.");
            if (ticket is null)
                return Denied("Билет не найден.");
            if (zone is null)
                return Denied("Зона не найдена.");

            if (!ticket.BelongsTo(visitor.Id))
                return Denied("Билет не принадлежит посетителю.");

            var currentTime = clock.Now;

            if (!ticket.IsValidAt(currentTime))
                return Denied("Срок действия билета истёк или ещё не начался.");

            if (!zone.IsAvailable)
                return Denied("Зона недоступна.");

            var visitDate = DateOnly.FromDateTime(currentTime);
            var visitTime = TimeOnly.FromDateTime(currentTime);

            if (!zone.OpeningHours.Contains(visitTime))
                return Denied("Зона закрыта в указанное время.");

            if (visitor.BirthDate > visitDate)
                return Denied("Посетитель ещё не родился на момент проверки.");

            if (visitor.GetAgeAt(visitDate) < zone.MinVisitorAge)
                return Denied($"Для посещения зоны необходим возраст не менее {zone.MinVisitorAge} лет.");

            var ticketAccessLevel = ticket.TicketType.AccessLevel;

            if (!Enum.IsDefined(ticketAccessLevel) || ticketAccessLevel < zone.RequiredAccessLevel)
                return Denied("Уровень доступа билета недостаточен.");

            var policyContext = new AccessPolicyContext(
                zone,
                visitor,
                ticketAccessLevel,
                visitDate,
                visitTime,
                HasAdditionalRestrictionPermission: ticketAccessLevel >= AccessLevel.Premium);

            if (!AccessPolicyResolver.IsAllowed(policyContext))
                return Denied("Политика доступа зоны запрещает проход.");

            return Result<CheckAccessResponse>.Success(new CheckAccessResponse(true, null));
        }

        private static Result<CheckAccessResponse> Denied(string reason) =>
            Result<CheckAccessResponse>.Success(new CheckAccessResponse(false, reason));
    }
}
