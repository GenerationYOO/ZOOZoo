using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Queries.Repositories;

namespace ZOOZoo.Application.Queries.Services
{
    public sealed class GetEmployeesQueryService
    {
        private readonly IEmployeeQueryRepository repository;

        public GetEmployeesQueryService(IEmployeeQueryRepository repository)
        {
            this.repository = repository;
        }

        public async Task<Result<IReadOnlyList<EmployeeReadModel>>> ExecuteAsync(GetEmployeesQuery? query = null)
        {
            query ??= new GetEmployeesQuery();
            var items = await repository.GetListAsync(query);
            return Result<IReadOnlyList<EmployeeReadModel>>.Success(items);
        }
    }
}
