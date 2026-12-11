using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Entities;

namespace ZOOZoo.Application.Abstractions.Repositories
{
    public interface IAnimalRepository
    {
        Task<Animal?> GetByIdAsync(int id);
        Task AddAsync(Animal animal);
        Task UpdateAsync(Animal animal);
        Task SaveChangesAsync();
    }
}
