using System;
using System.Collections.Generic;
using System.Text;

namespace ZOOZoo.Application.Queries.Services
{
    public sealed record VisitorReadModel(
        int Id,
        string Name,
        DateOnly BirthDate);
}
