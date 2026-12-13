using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Queries.Repositories;

namespace ZOOZoo.Application.Queries.Services
{
    public sealed class GetTicketTypesQueryService
    {
        private readonly ITicketTypeQueryRepository repository;

        public GetTicketTypesQueryService(ITicketTypeQueryRepository repository)
        {
            this.repository = repository;
        }

        public async Task<Result<IReadOnlyList<TicketTypeReadModel>>> ExecuteAsync(GetTicketTypesQuery? query = null)
        {
            query ??= new GetTicketTypesQuery();
            var items = await repository.GetListAsync(query);
            return Result<IReadOnlyList<TicketTypeReadModel>>.Success(items);
        }
    }
}