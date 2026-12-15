using Microsoft.EntityFrameworkCore;
using Npgsql;
using ZOOZoo.Domain.Domain.Enums;
using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;
using ZOOZoo.Domain.ValueObjects;
using ZOOZoo.Infrastructure;

namespace ZOOZoo.Tests.Infrastructure;

[Category("Integration")]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public abstract class DatabaseTestBase
{
    private readonly string databaseName = $"zoozoo_test_{Guid.NewGuid():N}";
    private bool databaseCreated;
    private string adminConnection = null!;
    private DbContextOptions<ZooDbContext> options = null!;

    [SetUp]
    public async Task CreateDatabase()
    {
        var connection = Environment.GetEnvironmentVariable("ZOOZOO_TEST_POSTGRES");
        if (string.IsNullOrWhiteSpace(connection))
            Assert.Ignore("Для интеграционных тестов задайте ZOOZOO_TEST_POSTGRES с правом CREATEDB.");

        var settings = new NpgsqlConnectionStringBuilder(connection)
        {
            Database = "postgres",
            Pooling = false
        };
        adminConnection = settings.ConnectionString;
        settings.Database = databaseName;
        options = new DbContextOptionsBuilder<ZooDbContext>().UseNpgsql(settings.ConnectionString).Options;

        await ExecuteAdminCommand($"CREATE DATABASE {databaseName}");
        databaseCreated = true;

        await using var db = CreateContext();
        await db.Database.MigrateAsync();
    }

    [TearDown]
    public async Task DropDatabase()
    {
        if (databaseCreated)
            await ExecuteAdminCommand($"DROP DATABASE {databaseName}");
    }

    private async Task ExecuteAdminCommand(string sql)
    {
        await using var connection = new NpgsqlConnection(adminConnection);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    protected ZooDbContext CreateContext() => new(options);

    protected static readonly DateTime Now = new(2026, 6, 15, 10, 0, 0, DateTimeKind.Utc);

    protected static Zone NewZone(string name = "Саванна") => new(
        0, name, AccessPolicy.Open, InteractionPolicy.Allowed, AccessLevel.Basic, 1,
        new OpeningHours(new TimeOnly(9, 0), new TimeOnly(18, 0)), true);

    protected static Animal NewAnimal(int speciesId, int zoneId, string name = "Лев") => new(
        0, name, speciesId, zoneId, HealthStatus.Healthy, true, FoodType.Carnivore,
        new FeedingWindow(new TimeOnly(10, 0), new TimeOnly(12, 0)));

    protected static TicketType NewTicketType(string code = "STD") =>
        TicketType.Create(0, code, "Стандарт", 500.50m, AccessLevel.Standard, PricingStrategy.Fixed);

    protected static Visitor NewVisitor(string name = "Иван") =>
        new(0, name, new DateOnly(2000, 2, 29), DateOnly.FromDateTime(Now));

    protected static async Task<Animal> AddAnimalAsync(ZooDbContext db)
    {
        var species = new Species(0, "Кошачьи");
        var zone = NewZone();
        db.AddRange(species, zone);
        await db.SaveChangesAsync();

        var animal = NewAnimal(species.Id, zone.Id);
        db.Animals.Add(animal);
        await db.SaveChangesAsync();
        return animal;
    }
}
