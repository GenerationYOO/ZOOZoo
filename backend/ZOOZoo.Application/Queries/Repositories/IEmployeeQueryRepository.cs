using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Application.Queries.Services;

namespace ZOOZoo.Application.Queries.Repositories
{
    public interface IEmployeeQueryRepository
    {
        public Task<IReadOnlyList<EmployeeReadModel>> GetListAsync(GetEmployeesQuery query);
    }
}
