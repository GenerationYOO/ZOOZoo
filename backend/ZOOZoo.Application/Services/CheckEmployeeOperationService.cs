using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Common.Results;

namespace ZOOZoo.Application.Services
{
    public sealed class CheckEmployeeOperationService
    {
        private readonly IEmployeeRepository employeeRepository;

        public CheckEmployeeOperationService(IEmployeeRepository employeeRepository)
        {
            this.employeeRepository = employeeRepository;
        }

        public async Task<Result<CheckEmployeeOperationResponse>> ExecuteAsync(
            CheckEmployeeOperationRequest request)
        {
            if (request is null)
            {
                return Result<CheckEmployeeOperationResponse>.Failure(
                    ApplicationError.ValidationError(
                        "EmployeeOperation.NullRequest",
                        "Запрос не может быть пустым."));
            }

            if (request.EmployeeId <= 0)
            {
                return Result<CheckEmployeeOperationResponse>.Failure(
                    ApplicationError.ValidationError(
                        "EmployeeOperation.InvalidId",
                        "ID сотрудника должен быть положительным."));
            }

            if (!Enum.IsDefined(request.Operation))
            {
                return Result<CheckEmployeeOperationResponse>.Failure(
                    ApplicationError.ValidationError(
                        "EmployeeOperation.InvalidOperation",
                        "Неизвестный тип операции."));
            }

            var employee = await employeeRepository.GetByIdAsync(request.EmployeeId);
            if (employee is null)
                return Denied("Сотрудник не найден.");

            if (!employee.IsAvailable)
                return Denied("Сотрудник недоступен для выполнения операций.");

            if (!employee.CanPerform(request.Operation))
                return Denied("Роль сотрудника не позволяет выполнить данную операцию.");

            return Result<CheckEmployeeOperationResponse>.Success(
                new CheckEmployeeOperationResponse(true, null));
        }

        private static Result<CheckEmployeeOperationResponse> Denied(string reason) =>
            Result<CheckEmployeeOperationResponse>.Success(new CheckEmployeeOperationResponse(false, reason));
    }
}
