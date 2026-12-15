using Microsoft.EntityFrameworkCore;
using Npgsql;
using ZOOZoo.Domain.Entities;
using ZOOZoo.Infrastructure;

namespace ZOOZoo.Tests.Infrastructure;

public class DatabaseConstraintTests : DatabaseTestBase
{
    [Test]
    public async Task TicketType_DuplicateCode_ViolatesUniqueIndex()
    {
        await using var db = CreateContext();
        db.TicketTypes.Add(NewTicketType());
        await db.SaveChangesAsync();

        db.TicketTypes.Add(NewTicketType());

        var error = AssertSaveFails(db, PostgresErrorCodes.UniqueViolation);
        Assert.That(error.ConstraintName, Is.EqualTo("IX_TicketTypes_Code"));
    }

    [Test]
    public async Task Visitor_NameLongerThan100Characters_IsRejected()
    {
        await using var db = CreateContext();
        db.Visitors.Add(NewVisitor(new string('A', 100)));
        await db.SaveChangesAsync();

        db.Visitors.Add(NewVisitor(new string('A', 101)));

        AssertSaveFails(db, PostgresErrorCodes.StringDataRightTruncation);
    }

    [Test]
    public async Task Visitor_NullName_ViolatesNotNullConstraint()
    {
        await using var db = CreateContext();
        // Прямой INSERT проверяет ограничение PostgreSQL в обход конструктора Visitor.
        var error = Assert.ThrowsAsync<PostgresException>(() => db.Database.ExecuteSqlRawAsync("""
            INSERT INTO "Visitors" ("Name", "BirthDate") VALUES (NULL, DATE '2000-01-01')
            """));

        Assert.That(error!.SqlState, Is.EqualTo(PostgresErrorCodes.NotNullViolation));
        Assert.That(error.ColumnName, Is.EqualTo("Name"));
    }

    [TestCase(true, "FK_Animals_Species_SpeciesId")]
    [TestCase(false, "FK_Animals_Zones_ZoneId")]
    public async Task Animal_MissingParent_ViolatesForeignKey(bool missingSpecies, string constraint)
    {
        await using var db = CreateContext();
        var species = new Species(0, "Лев");
        var zone = NewZone();
        db.AddRange(species, zone);
        await db.SaveChangesAsync();

        var animal = NewAnimal(missingSpecies ? int.MaxValue : species.Id, missingSpecies ? zone.Id : int.MaxValue);
        db.Animals.Add(animal);

        var error = AssertSaveFails(db, PostgresErrorCodes.ForeignKeyViolation);
        Assert.That(error.ConstraintName, Is.EqualTo(constraint));
    }

    [Test]
    public async Task DeleteZone_WithAnimal_IsRestrictedByDatabase()
    {
        await using var db = CreateContext();
        var animal = await AddAnimalAsync(db);

        await using var other = CreateContext();
        var zone = await other.Zones.SingleAsync(z => z.Id == animal.ZoneId);
        other.Zones.Remove(zone);

        var error = AssertSaveFails(other, PostgresErrorCodes.ForeignKeyViolation);
        Assert.That(error.ConstraintName, Is.EqualTo("FK_Animals_Zones_ZoneId"));
    }

    private static PostgresException AssertSaveFails(ZooDbContext db, string sqlState)
    {
        var error = Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        Assert.That(error!.InnerException, Is.TypeOf<PostgresException>());
        var postgres = (PostgresException)error.InnerException!;
        Assert.That(postgres.SqlState, Is.EqualTo(sqlState));
        return postgres;
    }
}
