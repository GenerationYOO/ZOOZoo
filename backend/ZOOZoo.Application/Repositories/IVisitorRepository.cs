using ZOOZoo.Domain.Domain.Entities;
using ZOOZoo.Domain.Entities;

namespace ZOOZoo.Application.Abstractions.Repositories
{
    public interface IVisitorRepository
    {
        Task<Visitor?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task AddAsync(Visitor visitor);
        Task SaveChangesAsync();
    }
}