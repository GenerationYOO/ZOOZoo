using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Queries.Repositories;

namespace ZOOZoo.Application.Queries.Services
{
    public sealed class GetZonesQueryService
    {
        private readonly IZoneQueryRepository repository;

        public GetZonesQueryService(IZoneQueryRepository repository)
        {
            this.repository = repository;
        }

        public async Task<Result<IReadOnlyList<ZoneReadModel>>> ExecuteAsync(GetZonesQuery? query = null)
        {
            query ??= new GetZonesQuery();
            var items = await repository.GetListAsync(query);
            return Result<IReadOnlyList<ZoneReadModel>>.Success(items);
        }
    }
}
