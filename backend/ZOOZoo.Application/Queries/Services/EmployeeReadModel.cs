using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Application.Queries.Services
{
    public sealed record EmployeeReadModel(
        int Id,
        string Name,
        EmployeeRole Role,
        bool IsAvailable);
}
