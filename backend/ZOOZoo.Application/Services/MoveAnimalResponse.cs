using System;
using System.Collections.Generic;
using System.Text;

namespace ZOOZoo.Application.Services
{
    public sealed record MoveAnimalResponse(int AnimalId, int ZoneId);
}
