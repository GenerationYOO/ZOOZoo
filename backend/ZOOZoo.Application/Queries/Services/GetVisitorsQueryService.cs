using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Queries.Repositories;

namespace ZOOZoo.Application.Queries.Services
{
    public sealed class GetVisitorsQueryService
    {
        private readonly IVisitorQueryRepository repository;

        public GetVisitorsQueryService(IVisitorQueryRepository repository)
        {
            this.repository = repository;
        }

        public async Task<Result<IReadOnlyList<VisitorReadModel>>> ExecuteAsync(GetVisitorsQuery? query = null)
        {
            query ??= new GetVisitorsQuery();
            var items = await repository.GetListAsync(query);
            return Result<IReadOnlyList<VisitorReadModel>>.Success(items);
        }
    }
}
