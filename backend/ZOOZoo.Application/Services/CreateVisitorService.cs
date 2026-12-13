using ZOOZoo.Application.Abstractions;
using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Domain.Entities;

namespace ZOOZoo.Application.Services
{
    public sealed class CreateVisitorService
    {
        private readonly IVisitorRepository visitorRepository;
        private readonly IClock clock;

        public CreateVisitorService(IVisitorRepository visitorRepository, IClock clock)
        {
            this.visitorRepository = visitorRepository;
            this.clock = clock;
        }

        public async Task<Result<CreateVisitorResponse>> ExecuteAsync(
            CreateVisitorRequest request)
        {
            var today = DateOnly.FromDateTime(clock.Now);
            var validationError = Validate(request, today);
            if (validationError is not null)
                return Result<CreateVisitorResponse>.Failure(validationError);

            Visitor visitor;
            try
            {
                visitor = new Visitor(
                    id: 0,
                    name: request.Name.Trim(),
                    birthDate: request.BirthDate,
                    currentDate: today);
            }
            catch (ArgumentException ex)
            {
                return Result<CreateVisitorResponse>.Failure(
                    ApplicationError.ValidationError("Visitor.InvalidData", ex.Message));
            }

            await visitorRepository.AddAsync(visitor);
            await visitorRepository.SaveChangesAsync();

            return Result<CreateVisitorResponse>.Success(
                new CreateVisitorResponse(visitor.Id, visitor.Name, visitor.BirthDate));
        }

        private static ApplicationError? Validate(CreateVisitorRequest request, DateOnly today)
        {
            if (request is null)
                return ApplicationError.ValidationError("Visitor.NullRequest", "Запрос не может быть пустым.");

            if (string.IsNullOrWhiteSpace(request.Name))
                return ApplicationError.ValidationError("Visitor.EmptyName", "Имя посетителя не может быть пустым.");

            if (request.BirthDate > today)
                return ApplicationError.ValidationError("Visitor.InvalidBirthDate",
                    "Дата рождения не может быть в будущем.");

            var minBirthDate = today.AddYears(-120);
            if (request.BirthDate < minBirthDate)
                return ApplicationError.ValidationError("Visitor.InvalidBirthDate",
                    "Дата рождения слишком далеко в прошлом.");

            return null;
        }
    }
}
