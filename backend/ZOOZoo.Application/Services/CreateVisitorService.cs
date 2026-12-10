using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Domain.Entities;

namespace ZOOZoo.Application.Services
{
    public sealed class CreateVisitorService
    {
        private readonly IVisitorRepository visitorRepository;

        public CreateVisitorService(IVisitorRepository visitorRepository)
        {
            this.visitorRepository = visitorRepository;
        }

        public async Task<Result<CreateVisitorResponse>> ExecuteAsync(
            CreateVisitorRequest request,
            CancellationToken cancellationToken = default)
        {
            var validationError = Validate(request);
            if (validationError is not null)
                return Result<CreateVisitorResponse>.Failure(validationError);

            Visitor visitor;
            try
            {
                visitor = new Visitor(
                    id: 0,
                    name: request.Name.Trim(),
                    birthDate: request.BirthDate);
            }
            catch (ArgumentException ex)
            {
                return Result<CreateVisitorResponse>.Failure(
                    ApplicationError.ValidationError("Visitor.InvalidData", ex.Message));
            }

            await visitorRepository.AddAsync(visitor, cancellationToken);
            await visitorRepository.SaveChangesAsync(cancellationToken);

            return Result<CreateVisitorResponse>.Success(
                new CreateVisitorResponse(visitor.Id, visitor.Name, visitor.BirthDate));
        }

        private static ApplicationError? Validate(CreateVisitorRequest request)
        {
            if (request is null)
                return ApplicationError.ValidationError("Visitor.NullRequest", "Запрос не может быть пустым.");

            if (string.IsNullOrWhiteSpace(request.Name))
                return ApplicationError.ValidationError("Visitor.EmptyName", "Имя посетителя не может быть пустым.");

            var today = DateOnly.FromDateTime(DateTime.Today);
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
