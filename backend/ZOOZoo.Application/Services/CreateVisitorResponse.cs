using System;
using System.Collections.Generic;
using System.Text;

namespace ZOOZoo.Application.Services
{
    public sealed record CreateVisitorResponse(int Id, string Name, DateOnly BirthDate);
}
