using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Entities;

namespace ZOOZoo.Application.Abstractions.Repositories
{
    public interface IAnimalRepository
    {
        Task<Animal?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task AddAsync(Animal animal, CancellationToken cancellationToken = default);
        Task UpdateAsync(Animal animal, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
