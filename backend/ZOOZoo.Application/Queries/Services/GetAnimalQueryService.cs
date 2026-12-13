using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Queries.Repositories;

namespace ZOOZoo.Application.Queries.Services
{
    public sealed class GetAnimalsQueryService
    {
        private readonly IAnimalQueryRepository repository;

        public GetAnimalsQueryService(IAnimalQueryRepository repository)
        {
            this.repository = repository;
        }

        public async Task<Result<IReadOnlyList<AnimalReadModel>>> ExecuteAsync(GetAnimalsQuery? query = null)
        {
            query ??= new GetAnimalsQuery();

            if (query.ZoneId is <= 0 || query.SpeciesId is <= 0)
                return Result<IReadOnlyList<AnimalReadModel>>.Failure(
                    ApplicationError.ValidationError("Animals.InvalidFilter", "ID зоны и вида должны быть положительными."));

            var items = await repository.GetListAsync(query);
            return Result<IReadOnlyList<AnimalReadModel>>.Success(items);
        }
    }
}
