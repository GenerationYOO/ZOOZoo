using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Application.Queries.Services
{
    public sealed record GetEmployeesQuery(
        string? SearchName = null,
        EmployeeRole? Role = null,
        bool? IsAvailable = null);
}
