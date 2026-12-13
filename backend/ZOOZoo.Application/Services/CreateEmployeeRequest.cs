using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Application.Services
{
    public sealed record class CreateEmployeeRequest
    {
        public required string Name { get; init; } = string.Empty;
        public required EmployeeRole RoleName { get; init; }
        public required bool IsAvailable { get; init; } = true;
    }
}
