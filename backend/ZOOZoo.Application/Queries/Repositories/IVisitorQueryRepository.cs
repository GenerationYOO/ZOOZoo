using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Application.Queries.Services;

namespace ZOOZoo.Application.Queries.Repositories
{
    public interface IVisitorQueryRepository
    {
        public Task<IReadOnlyList<VisitorReadModel>> GetListAsync(GetVisitorsQuery query);
    }
}
