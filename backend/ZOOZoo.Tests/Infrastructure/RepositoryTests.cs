using ZOOZoo.Application.Queries.Services;
using ZOOZoo.Domain.Domain.Entities;
using ZOOZoo.Domain.Domain.Enums;
using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;
using ZOOZoo.Infrastructure.Repositories;

namespace ZOOZoo.Tests.Infrastructure;

public class RepositoryTests : DatabaseTestBase
{
    [Test]
    public async Task SpeciesRepository_FindsExistingSpeciesAndRejectsMissingId()
    {
        await using var db = CreateContext();
        var species = new Species(0, "Лев");
        db.Species.Add(species);
        await db.SaveChangesAsync();

        await using var read = CreateContext();
        var repository = new SpeciesRepository(read);
        Assert.That(await repository.ExistsAsync(species.Id), Is.True);
        Assert.That(await repository.ExistsAsync(species.Id + 1), Is.False);
        var saved = await repository.GetByIdAsync(species.Id);
        Assert.That(saved!.Name, Is.EqualTo(species.Name));
    }

    [Test]
    public async Task ZoneRepository_LoadsOpeningHoursAndFiltersByName()
    {
        await using var db = CreateContext();
        var zone = NewZone("Savanna");
        db.AddRange(zone, NewZone("Forest"));
        await db.SaveChangesAsync();

        await using var read = CreateContext();
        var repository = new ZoneRepository(read);
        Assert.That(await repository.ExistsAsync(zone.Id), Is.True);
        var saved = await repository.GetByIdAsync(zone.Id);
        Assert.That(saved!.OpeningHours, Is.EqualTo(zone.OpeningHours));
        var rows = await new ZoneQueryRepository(read).GetListAsync(new GetZonesQuery(SearchName: " SAV "));
        Assert.That(rows.Select(r => r.Id), Is.EqualTo(new[] { zone.Id }));
    }

    [Test]
    public async Task TicketTypeRepository_LoadsPriceAndFiltersByAccessLevel()
    {
        await using var db = CreateContext();
        var type = NewTicketType();
        var other = TicketType.Create(0, "VIP", "Премиум", 900m, AccessLevel.Premium, PricingStrategy.Fixed);
        db.AddRange(type, other);
        await db.SaveChangesAsync();

        await using var read = CreateContext();
        var saved = await new TicketTypeRepository(read).GetByIdAsync(type.Id);
        Assert.That(saved!.BasePrice, Is.EqualTo(type.BasePrice));
        var rows = await new TicketTypeQueryRepository(read).GetListAsync(
            new GetTicketTypesQuery(AccessLevel: AccessLevel.Standard));
        Assert.That(rows.Select(r => r.Id), Is.EqualTo(new[] { type.Id }));
    }

    [Test]
    public async Task AnimalRepository_SavesAnimalAndFiltersByZone()
    {
        await using var db = CreateContext();
        var species = new Species(0, "Лев");
        var first = NewZone();
        var second = NewZone("Вольер");
        db.AddRange(species, first, second);
        await db.SaveChangesAsync();

        var animals = new AnimalRepository(db);
        var lion = NewAnimal(species.Id, first.Id, "Марс");
        await animals.AddAsync(lion);
        await animals.AddAsync(NewAnimal(species.Id, second.Id, "Луна"));
        await animals.SaveChangesAsync();

        await using var read = CreateContext();
        var saved = await new AnimalRepository(read).GetByIdAsync(lion.Id);
        Assert.That(saved, Is.Not.Null);
        Assert.That(saved!.Name, Is.EqualTo(lion.Name));
        Assert.That(saved.DietType, Is.EqualTo(lion.DietType));
        Assert.That(saved.FeedingWindow, Is.EqualTo(lion.FeedingWindow));

        var rows = await new AnimalQueryRepository(read).GetListAsync(new GetAnimalsQuery(ZoneId: first.Id));
        Assert.That(rows.Select(r => r.Id), Is.EqualTo(new[] { lion.Id }));
    }

    [Test]
    public async Task VisitorRepository_SavesBirthDateAndFindsVisitorByName()
    {
        await using var db = CreateContext();
        var visitors = new VisitorRepository(db);
        var visitor = NewVisitor("Anna");
        await visitors.AddAsync(visitor);
        await visitors.AddAsync(NewVisitor("Ivan"));
        await visitors.SaveChangesAsync();

        await using var read = CreateContext();
        var repository = new VisitorRepository(read);
        Assert.That(await repository.ExistsAsync(visitor.Id), Is.True);
        Assert.That(await repository.GetByIdAsync(-1), Is.Null);
        var saved = await repository.GetByIdAsync(visitor.Id);
        Assert.That(saved!.BirthDate, Is.EqualTo(visitor.BirthDate));

        var rows = await new VisitorQueryRepository(read).GetListAsync(new GetVisitorsQuery(" ANN "));
        Assert.That(rows.Select(r => r.Id), Is.EqualTo(new[] { visitor.Id }));
    }

    [Test]
    public async Task EmployeeRepository_UpdatesRoleAndFiltersEmployees()
    {
        await using var db = CreateContext();
        var employees = new EmployeeRepository(db);
        var employee = new Employee(0, "Анна", EmployeeRole.Guide, true);
        await employees.AddAsync(employee);
        await employees.AddAsync(new Employee(0, "Иван", EmployeeRole.Guide, true));
        await employees.SaveChangesAsync();

        employee.ChangeRole(EmployeeRole.Zookeeper);
        await employees.UpdateAsync(employee);
        await employees.SaveChangesAsync();

        await using var read = CreateContext();
        var saved = await new EmployeeRepository(read).GetByIdAsync(employee.Id);
        Assert.That(saved!.RoleName, Is.EqualTo(EmployeeRole.Zookeeper));
        var rows = await new EmployeeQueryRepository(read).GetListAsync(
            new GetEmployeesQuery(Role: EmployeeRole.Zookeeper));
        Assert.That(rows.Select(r => r.Id), Is.EqualTo(new[] { employee.Id }));
    }

    [Test]
    public async Task FoodRepository_SavesVitaminsAndExcludesUnavailableFood()
    {
        await using var db = CreateContext();
        var foods = new FoodRepository(db);
        var meat = Food.Create(0, "Мясо", FoodCategory.Meat, FoodUnit.Kilogram, ["B6", "B12"]);
        var fish = Food.Create(0, "Рыба", FoodCategory.Fish, FoodUnit.Kilogram);
        await foods.AddAsync(meat);
        await foods.AddAsync(fish);
        await foods.SaveChangesAsync();

        fish.SetAvailability(false);
        await foods.UpdateAsync(fish);
        await foods.SaveChangesAsync();

        await using var read = CreateContext();
        var repository = new FoodRepository(read);
        var saved = await repository.GetByIdAsync(meat.Id);
        Assert.That(saved!.Vitamins, Is.EqualTo(meat.Vitamins));
        var available = await repository.GetAvailableAsync();
        Assert.That(available.Select(f => f.Id), Is.EqualTo(new[] { meat.Id }));

        var rows = await new FoodQueryRepository(read).GetListAsync(new GetFoodsQuery(IsAvailable: false));
        Assert.That(rows.Select(r => r.Id), Is.EqualTo(new[] { fish.Id }));
    }

    [Test]
    public async Task TicketRepository_SavesPriceAndPeriodAndLoadsTicketType()
    {
        await using var db = CreateContext();
        var visitor = NewVisitor();
        var type = NewTicketType();
        db.AddRange(visitor, type);
        await db.SaveChangesAsync();

        var ticket = Ticket.Create(0, visitor, type, Now, Now.AddHours(8), 250.25m, Now, Now);
        var tickets = new TicketRepository(db);
        await tickets.AddAsync(ticket);
        await tickets.SaveChangesAsync();

        await using var read = CreateContext();
        var saved = await new TicketRepository(read).GetByIdAsync(ticket.Id);
        Assert.That(saved, Is.Not.Null);
        Assert.That(saved!.Price, Is.EqualTo(250.25m));
        Assert.That(saved.ValidityPeriod, Is.EqualTo(ticket.ValidityPeriod));
        Assert.That(saved.TicketType.Code, Is.EqualTo(type.Code));
    }
}
