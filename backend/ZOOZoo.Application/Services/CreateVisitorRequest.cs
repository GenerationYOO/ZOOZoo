using System;
using System.Collections.Generic;
using System.Text;

namespace ZOOZoo.Application.Services
{
    public sealed record CreateVisitorRequest
    {
        public required string Name { get; init; }
        public required DateOnly BirthDate { get; init; }
    }
}
