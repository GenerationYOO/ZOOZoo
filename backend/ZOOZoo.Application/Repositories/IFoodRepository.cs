using ZOOZoo.Domain.Domain.Entities;

namespace ZOOZoo.Application.Abstractions.Repositories
{
    public interface IFoodRepository
    {
        Task<Food?> GetByIdAsync(int id);
        Task<IReadOnlyList<Food>> GetAvailableAsync();
        Task AddAsync(Food food);
        Task UpdateAsync(Food food);
        Task SaveChangesAsync();
    }
}