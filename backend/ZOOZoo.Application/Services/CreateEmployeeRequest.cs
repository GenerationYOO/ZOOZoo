using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Application.Services
{
    /// <summary>Данные для создания сотрудника.</summary>
    public sealed record class CreateEmployeeRequest
    {
        /// <summary>Обязательное имя сотрудника.</summary>
        public required string Name { get; init; } = string.Empty;

        /// <summary>Обязательная роль сотрудника.</summary>
        public required EmployeeRole RoleName { get; init; }

        /// <summary>Обязательный признак доступности сотрудника.</summary>
        public required bool IsAvailable { get; init; } = true;
    }
}
