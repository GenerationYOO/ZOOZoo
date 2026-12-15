using Microsoft.EntityFrameworkCore;
using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Queries.Repositories;
using ZOOZoo.Application.Queries.Services;
using ZOOZoo.Domain.Domain.Entities;
using ZOOZoo.Domain.Entities;

namespace ZOOZoo.Infrastructure.Repositories;

public sealed class AnimalRepository(ZooDbContext context) : IAnimalRepository
{
    public Task<Animal?> GetByIdAsync(int id) => context.Animals.FirstOrDefaultAsync(x => x.Id == id);
    public Task AddAsync(Animal animal) => context.Animals.AddAsync(animal).AsTask();
    public Task UpdateAsync(Animal animal) { context.Animals.Update(animal); return Task.CompletedTask; }
    public Task SaveChangesAsync() => context.SaveChangesAsync();
}

public sealed class VisitorRepository(ZooDbContext context) : IVisitorRepository
{
    public Task<Visitor?> GetByIdAsync(int id) => context.Visitors.FirstOrDefaultAsync(x => x.Id == id);
    public Task<bool> ExistsAsync(int id) => context.Visitors.AnyAsync(x => x.Id == id);
    public Task AddAsync(Visitor visitor) => context.Visitors.AddAsync(visitor).AsTask();
    public Task SaveChangesAsync() => context.SaveChangesAsync();
}

public sealed class EmployeeRepository(ZooDbContext context) : IEmployeeRepository
{
    public Task<Employee?> GetByIdAsync(int id) => context.Employees.FirstOrDefaultAsync(x => x.Id == id);
    public Task AddAsync(Employee employee) => context.Employees.AddAsync(employee).AsTask();
    public Task UpdateAsync(Employee employee) { context.Employees.Update(employee); return Task.CompletedTask; }
    public Task SaveChangesAsync() => context.SaveChangesAsync();
}

public sealed class ZoneRepository(ZooDbContext context) : IZoneRepository
{
    public Task<Zone?> GetByIdAsync(int id) => context.Zones.FirstOrDefaultAsync(x => x.Id == id);
    public Task<bool> ExistsAsync(int id) => context.Zones.AnyAsync(x => x.Id == id);
}

public sealed class SpeciesRepository(ZooDbContext context) : ISpeciesRepository
{
    public Task<Species?> GetByIdAsync(int id) => context.Species.FirstOrDefaultAsync(x => x.Id == id);
    public Task<bool> ExistsAsync(int id) => context.Species.AnyAsync(x => x.Id == id);
}

public sealed class TicketTypeRepository(ZooDbContext context) : ITicketTypeRepository
{
    public Task<TicketType?> GetByIdAsync(int id) => context.TicketTypes.FirstOrDefaultAsync(x => x.Id == id);
}

public sealed class TicketRepository(ZooDbContext context) : ITicketRepository
{
    public Task<Ticket?> GetByIdAsync(int id) =>
    context.Tickets
        .Include(ticket => ticket.TicketType)
        .FirstOrDefaultAsync(ticket => ticket.Id == id);
    public Task AddAsync(Ticket ticket) => context.Tickets.AddAsync(ticket).AsTask();
    public Task SaveChangesAsync() => context.SaveChangesAsync();
}

public sealed class FoodRepository(ZooDbContext context) : IFoodRepository
{
    public Task<Food?> GetByIdAsync(int id) => context.Foods.FirstOrDefaultAsync(x => x.Id == id);
    public async Task<IReadOnlyList<Food>> GetAvailableAsync() => await context.Foods.Where(x => x.IsAvailable).ToListAsync();
    public Task AddAsync(Food food) => context.Foods.AddAsync(food).AsTask();
    public Task UpdateAsync(Food food) { context.Foods.Update(food); return Task.CompletedTask; }
    public Task SaveChangesAsync() => context.SaveChangesAsync();
}

public sealed class AnimalQueryRepository(ZooDbContext context) : IAnimalQueryRepository
{
    public async Task<IReadOnlyList<AnimalReadModel>> GetListAsync(GetAnimalsQuery query)
    {
        var items = context.Animals.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.SearchName))
        {
            var search = query.SearchName.Trim().ToLower();
            items = items.Where(x => x.Name.ToLower().Contains(search));
        }
        if (query.ZoneId.HasValue) items = items.Where(x => x.ZoneId == query.ZoneId.Value);
        if (query.SpeciesId.HasValue) items = items.Where(x => x.SpeciesId == query.SpeciesId.Value);
        if (query.HealthStatus.HasValue) items = items.Where(x => x.HealthStatus == query.HealthStatus.Value);
        if (query.InteractionAllowed.HasValue) items = items.Where(x => x.InteractionAllowed == query.InteractionAllowed.Value);

        return await items.Select(x => new AnimalReadModel(
            x.Id, x.Name, x.SpeciesId, x.ZoneId, x.HealthStatus, x.InteractionAllowed,
            x.DietType, x.FeedingWindow.Start, x.FeedingWindow.End, x.LastFedAt)).ToListAsync();
    }
}

public sealed class ZoneQueryRepository(ZooDbContext context) : IZoneQueryRepository
{
    public async Task<IReadOnlyList<ZoneReadModel>> GetListAsync(GetZonesQuery query)
    {
        var items = context.Zones.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.SearchName))
        {
            var search = query.SearchName.Trim().ToLower();
            items = items.Where(x => x.Name.ToLower().Contains(search));
        }
        if (query.IsAvailable.HasValue) items = items.Where(x => x.IsAvailable == query.IsAvailable.Value);
        if (query.AccessPolicy.HasValue) items = items.Where(x => x.AccessPolicyCode == query.AccessPolicy.Value);
        if (query.InteractionPolicy.HasValue) items = items.Where(x => x.InteractionPolicyCode == query.InteractionPolicy.Value);

        return await items.Select(x => new ZoneReadModel(
            x.Id, x.Name, null, x.IsAvailable, x.MinVisitorAge, x.RequiredAccessLevel,
            x.AccessPolicyCode, x.InteractionPolicyCode, x.OpeningHours.Start, x.OpeningHours.End)).ToListAsync();
    }
}

public sealed class EmployeeQueryRepository(ZooDbContext context) : IEmployeeQueryRepository
{
    public async Task<IReadOnlyList<EmployeeReadModel>> GetListAsync(GetEmployeesQuery query)
    {
        var items = context.Employees.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.SearchName))
        {
            var search = query.SearchName.Trim().ToLower();
            items = items.Where(x => x.Name.ToLower().Contains(search));
        }
        if (query.Role.HasValue) items = items.Where(x => x.RoleName == query.Role.Value);
        if (query.IsAvailable.HasValue) items = items.Where(x => x.IsAvailable == query.IsAvailable.Value);

        return await items.Select(x => new EmployeeReadModel(x.Id, x.Name, x.RoleName, x.IsAvailable)).ToListAsync();
    }
}

public sealed class VisitorQueryRepository(ZooDbContext context) : IVisitorQueryRepository
{
    public async Task<IReadOnlyList<VisitorReadModel>> GetListAsync(GetVisitorsQuery query)
    {
        var items = context.Visitors.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.SearchName))
        {
            var search = query.SearchName.Trim().ToLower();
            items = items.Where(x => x.Name.ToLower().Contains(search));
        }
        return await items.Select(x => new VisitorReadModel(x.Id, x.Name, x.BirthDate)).ToListAsync();
    }
}

public sealed class TicketTypeQueryRepository(ZooDbContext context) : ITicketTypeQueryRepository
{
    public async Task<IReadOnlyList<TicketTypeReadModel>> GetListAsync(GetTicketTypesQuery query)
    {
        var items = context.TicketTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.SearchName))
        {
            var search = query.SearchName.Trim().ToLower();
            items = items.Where(x => x.Name.ToLower().Contains(search));
        }
        if (query.AccessLevel.HasValue) items = items.Where(x => x.AccessLevel == query.AccessLevel.Value);
        return await items.Select(x => new TicketTypeReadModel(x.Id, x.Name, x.BasePrice, x.AccessLevel, TimeSpan.Zero)).ToListAsync();
    }
}

public sealed class FoodQueryRepository(ZooDbContext context) : IFoodQueryRepository
{
    public async Task<IReadOnlyList<FoodReadModel>> GetListAsync(GetFoodsQuery query)
    {
        var items = context.Foods.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.SearchName))
        {
            var search = query.SearchName.Trim().ToLower();
            items = items.Where(x => x.Name.ToLower().Contains(search));
        }
        if (query.Category.HasValue) items = items.Where(x => x.FoodCategory == query.Category.Value);
        if (query.IsAvailable.HasValue) items = items.Where(x => x.IsAvailable == query.IsAvailable.Value);

        return await items.Select(x => new FoodReadModel(
            x.Id, x.Name, x.Description, x.FoodCategory, x.FoodUnit,
            x.Vitamins, x.IsAvailable)).ToListAsync();
    }
}
