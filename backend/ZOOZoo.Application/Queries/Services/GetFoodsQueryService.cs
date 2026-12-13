using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Queries.Repositories;

namespace ZOOZoo.Application.Queries.Services
{
    public sealed class GetFoodsQueryService
    {
        private readonly IFoodQueryRepository repository;

        public GetFoodsQueryService(IFoodQueryRepository repository)
        {
            this.repository = repository;
        }

        public async Task<Result<IReadOnlyList<FoodReadModel>>> ExecuteAsync(GetFoodsQuery? query = null)
        {
            query ??= new GetFoodsQuery();
            var items = await repository.GetListAsync(query);
            return Result<IReadOnlyList<FoodReadModel>>.Success(items);
        }
    }
}
