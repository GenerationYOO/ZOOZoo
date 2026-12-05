using ZOOZoo.Domain.Domain.Entities;

namespace ZOOZoo.Application.Abstractions.Repositories
{
    public interface IFoodRepository
    {
        Task<Food?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Food>> GetAvailableAsync(CancellationToken cancellationToken = default);
        Task AddAsync(Food food, CancellationToken cancellationToken = default);
        Task UpdateAsync(Food food, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}