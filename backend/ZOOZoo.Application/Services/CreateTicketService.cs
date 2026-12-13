using ZOOZoo.Application.Abstractions;
using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Policies;

namespace ZOOZoo.Application.Services
{
    public sealed class CreateTicketService
    {
        private readonly IVisitorRepository visitorRepository;
        private readonly ITicketTypeRepository ticketTypeRepository;
        private readonly ITicketRepository ticketRepository;
        private readonly IClock clock;

        public CreateTicketService(
            IVisitorRepository visitorRepository,
            ITicketTypeRepository ticketTypeRepository,
            ITicketRepository ticketRepository,
            IClock clock)
        {
            this.visitorRepository = visitorRepository;
            this.ticketTypeRepository = ticketTypeRepository;
            this.ticketRepository = ticketRepository;
            this.clock = clock;
        }

        public async Task<Result<CreateTicketResponse>> ExecuteAsync(CreateTicketRequest request)
        {
            var validationError = Validate(request);
            if (validationError is not null)
                return Result<CreateTicketResponse>.Failure(validationError);

            var visitor = await visitorRepository.GetByIdAsync(request.VisitorId);
            if (visitor is null)
                return Result<CreateTicketResponse>.Failure(
                    ApplicationError.NotFound("Visitor.NotFound", $"Посетитель с ID {request.VisitorId} не найден."));

            var ticketType = await ticketTypeRepository.GetByIdAsync(request.TicketTypeId);
            if (ticketType is null)
                return Result<CreateTicketResponse>.Failure(
                    ApplicationError.NotFound("TicketType.NotFound", $"Тип билета с ID {request.TicketTypeId} не найден."));

            var createdAt = clock.Now;

            if (request.ValidFrom >= request.ValidTo)
                return Result<CreateTicketResponse>.Failure(
                    ApplicationError.ValidationError("Ticket.InvalidPeriod",
                        "Дата начала действия должна быть раньше даты окончания."));

            if (request.ValidTo <= createdAt)
                return Result<CreateTicketResponse>.Failure(
                    ApplicationError.ValidationError("Ticket.InvalidPeriod",
                        "Дата окончания действия билета должна быть позже даты создания."));

            decimal price;
            try
            {
                var strategy = TicketPricingStrategyResolver.Resolve(ticketType.PricingStrategyCode);
                var visitorAge = visitor.GetAgeAt(DateOnly.FromDateTime(request.ValidFrom));
                price = strategy.CalculatePrice(ticketType.BasePrice, visitorAge);
            }
            catch (NotSupportedException ex)
            {
                return Result<CreateTicketResponse>.Failure(
                    ApplicationError.ConfigurationError("PricingStrategy.NotSupported", ex.Message));
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return Result<CreateTicketResponse>.Failure(
                    ApplicationError.ConfigurationError("PricingStrategy.Invalid", ex.Message));
            }

            Ticket ticket;
            try
            {
                ticket = Ticket.Create(
                    id: 0,
                    visitor: visitor,
                    ticketType: ticketType,
                    validFrom: request.ValidFrom,
                    validTo: request.ValidTo,
                    price: price,
                    createdAt: createdAt,
                    currentTime: createdAt);
            }
            catch (ArgumentException ex)
            {
                return Result<CreateTicketResponse>.Failure(
                    ApplicationError.ValidationError("Ticket.InvalidData", ex.Message));
            }

            await ticketRepository.AddAsync(ticket);
            await ticketRepository.SaveChangesAsync();

            return Result<CreateTicketResponse>.Success(new CreateTicketResponse(
                Id: ticket.Id,
                VisitorId: ticket.VisitorId,
                TicketTypeId: ticket.TicketTypeId,
                ValidFrom: ticket.ValidFrom,
                ValidTo: ticket.ValidTo,
                Price: ticket.Price,
                CreatedAt: ticket.CreatedAt));
        }

        private static ApplicationError? Validate(CreateTicketRequest request)
        {
            if (request is null)
                return ApplicationError.ValidationError("Ticket.NullRequest", "Запрос не может быть пустым.");

            if (request.VisitorId <= 0)
                return ApplicationError.ValidationError("Ticket.InvalidVisitorId", "Некорректный ID посетителя.");

            if (request.TicketTypeId <= 0)
                return ApplicationError.ValidationError("Ticket.InvalidTicketTypeId", "Некорректный ID типа билета.");

            if (request.ValidFrom >= request.ValidTo)
                return ApplicationError.ValidationError("Ticket.InvalidPeriod",
                    "Дата начала действия должна быть раньше даты окончания.");

            return null;
        }
    }
}
