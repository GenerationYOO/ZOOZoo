using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Application.Queries.Services;

namespace ZOOZoo.Application.Queries.Repositories
{
    public interface IFoodQueryRepository
    {
        public Task<IReadOnlyList<FoodReadModel>> GetListAsync(GetFoodsQuery query);
    }
}