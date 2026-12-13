using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Domain.Domain.SharedCode;
using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Application.Services
{
    public sealed class CreateEmployeeService
    {
        private readonly IEmployeeRepository employees;

        public CreateEmployeeService(IEmployeeRepository employees)
        {
            this.employees = employees;
        }

        public async Task<Result<int>> CreateEmployeeAsync(CreateEmployeeRequest request)
        {
            if(string.IsNullOrWhiteSpace(request.Name))
                return Result<int>.Failure(new ApplicationError(ErrorType.ValidationError, 
                    "Employee.EmptyName", "Имя сотрудника не может быть пустым."));

            if (!Enum.IsDefined(request.RoleName))
                return Result<int>.Failure(new ApplicationError(
                    ErrorType.ValidationError,
                    "Employee.InvalidRole",
                    "Указана неизвестная роль сотрудника."));

            if(request.IsAvailable != true && request.IsAvailable != false)
                return Result<int>.Failure(new ApplicationError(
                    ErrorType.ValidationError,
                    "Employee.InvalidAvailability",
                    "Недопустимое значение доступности сотрудника."));

            var employee = new Employee(0, request.Name, request.RoleName, request.IsAvailable);

            await employees.AddAsync(employee);
            await employees.SaveChangesAsync();

            return Result<int>.Success(employee.Id);
        }
    }
}
