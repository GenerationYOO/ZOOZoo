using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Application.Queries.Services;

namespace ZOOZoo.Application.Queries.Repositories
{
    public interface ITicketTypeQueryRepository
    {
        public Task<IReadOnlyList<TicketTypeReadModel>> GetListAsync(GetTicketTypesQuery query);
    }
}
