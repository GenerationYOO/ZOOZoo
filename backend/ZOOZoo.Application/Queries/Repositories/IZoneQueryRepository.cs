using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Application.Queries.Services;

namespace ZOOZoo.Application.Queries.Repositories
{
    public interface IZoneQueryRepository
    {
        public Task<IReadOnlyList<ZoneReadModel>> GetListAsync(GetZonesQuery query);
    }
}
