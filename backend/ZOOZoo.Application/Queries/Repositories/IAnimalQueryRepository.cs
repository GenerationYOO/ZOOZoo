using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Application.Queries.Services;

namespace ZOOZoo.Application.Queries.Repositories
{
    public interface IAnimalQueryRepository
    {
        public Task<IReadOnlyList<AnimalReadModel>> GetListAsync(GetAnimalsQuery query);
    }
}
