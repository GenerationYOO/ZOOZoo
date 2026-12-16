using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using ZOOZoo.Infrastructure;

namespace ZOOZoo.Tests.Infrastructure;

public class MigrationTests : DatabaseTestBase
{
    [Test]
    public async Task Migrate_EmptyDatabase_AppliesAllMigrationsAndCreatesTables()
    {
        await using var db = CreateContext();
        var applied = await db.Database.GetAppliedMigrationsAsync();
        var tables = await db.Database.SqlQueryRaw<string>("""
            SELECT table_name::text AS "Value" FROM information_schema.tables
            WHERE table_schema = 'public' AND table_type = 'BASE TABLE'
            """).ToListAsync();

        Assert.That(applied, Is.EqualTo(db.Database.GetMigrations()));
        Assert.That(await db.Database.GetPendingMigrationsAsync(), Is.Empty);
        Assert.That(tables, Is.SupersetOf(new[]
        {
            "Animals", "Employees", "Foods", "Species", "Tickets", "TicketTypes", "Visitors", "Zones"
        }));
    }
}

public class MigrationModelTests
{
    [Test]
    public void Migrations_MatchCurrentModelAndGeneratePostgreSqlScript()
    {
        var options = new DbContextOptionsBuilder<ZooDbContext>().UseNpgsql().Options;
        using var db = new ZooDbContext(options);

        var sql = db.GetService<IMigrator>().GenerateScript();

        Assert.That(db.Database.HasPendingModelChanges(), Is.False);
        Assert.That(sql, Does.Contain("CREATE TABLE \"Animals\""));
        Assert.That(sql, Does.Contain("RENAME COLUMN \"FoodType\" TO \"DietType\""));
        Assert.That(sql, Does.Contain("CREATE TABLE \"Foods\""));
    }
}
