using System;
using System.Collections.Generic;
using System.Text;

namespace ZOOZoo.Application.Services
{
    public sealed record MoveAnimalRequest
    {
        public required int AnimalId { get; init; }
        public required int NewZoneId { get; init; }
    }
}
