using ZOOZoo.Domain.Domain.Entities;
using ZOOZoo.Domain.Entities;

namespace ZOOZoo.Application.Abstractions.Repositories
{
    public interface IZoneRepository
    {
        Task<Zone?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}