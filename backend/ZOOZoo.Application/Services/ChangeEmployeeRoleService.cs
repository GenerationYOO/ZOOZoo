using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Application.Services
{
    public sealed class ChangeEmployeeRoleService
    {
        private readonly IEmployeeRepository employeeRepository;

        public ChangeEmployeeRoleService(IEmployeeRepository employeeRepository)
        {
            this.employeeRepository = employeeRepository;
        }

        public async Task<Result<ChangeEmployeeRoleResponse>> ExecuteAsync(ChangeEmployeeRoleRequest request)
        {
            if (request is null)
                return Result<ChangeEmployeeRoleResponse>.Failure(
                    ApplicationError.ValidationError("Employee.NullRequest", "Запрос не может быть пустым."));

            if (request.EmployeeId <= 0)
                return Result<ChangeEmployeeRoleResponse>.Failure(
                    ApplicationError.ValidationError("Employee.InvalidId", "Некорректный ID сотрудника."));

            var employee = await employeeRepository.GetByIdAsync(request.EmployeeId);
            if (employee is null)
                return Result<ChangeEmployeeRoleResponse>.Failure(
                    ApplicationError.NotFound("Employee.NotFound", $"Сотрудник с ID {request.EmployeeId} не найден."));

            if (!Enum.IsDefined(request.NewRole))
                return Result<ChangeEmployeeRoleResponse>.Failure(
                    ApplicationError.ValidationError("Employee.InvalidRole", "Недопустимая роль сотрудника."));

            try
            {
                employee.ChangeRole(request.NewRole);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return Result<ChangeEmployeeRoleResponse>.Failure(
                    ApplicationError.ValidationError("Employee.InvalidRole", ex.Message));
            }

            await employeeRepository.UpdateAsync(employee);
            await employeeRepository.SaveChangesAsync();

            return Result<ChangeEmployeeRoleResponse>.Success(
                new ChangeEmployeeRoleResponse(employee.Id, employee.RoleName));
        }
    }
}