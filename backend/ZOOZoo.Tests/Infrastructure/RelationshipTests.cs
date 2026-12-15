using Microsoft.EntityFrameworkCore;
using ZOOZoo.Domain.Entities;

namespace ZOOZoo.Tests.Infrastructure;

public class RelationshipTests : DatabaseTestBase
{
    [Test]
    public async Task Animal_LoadsRelatedSpeciesAndZone()
    {
        await using var db = CreateContext();
        var animal = await AddAnimalAsync(db);

        await using var read = CreateContext();
        var saved = await read.Animals.Include(a => a.Species).Include(a => a.Zone)
            .SingleAsync(a => a.Id == animal.Id);

        Assert.That(saved.Species.Id, Is.EqualTo(animal.SpeciesId));
        Assert.That(saved.Zone.Id, Is.EqualTo(animal.ZoneId));
        Assert.That(saved.Species.Animals, Does.Contain(saved));
        Assert.That(saved.Zone.Animals, Does.Contain(saved));

        Assert.That(saved.Zone.OpeningHours, Is.EqualTo(animal.Zone.OpeningHours));
    }

    [Test]
    public async Task Ticket_LoadsRelatedVisitorAndTicketType()
    {
        await using var db = CreateContext();
        var visitor = NewVisitor();
        var type = NewTicketType();
        db.AddRange(visitor, type);
        await db.SaveChangesAsync();
        var ticket = Ticket.Create(0, visitor, type, Now, Now.AddDays(1), type.BasePrice, Now, Now);
        db.Tickets.Add(ticket);
        await db.SaveChangesAsync();

        await using var read = CreateContext();
        var saved = await read.Tickets.Include(t => t.Visitor).Include(t => t.TicketType)
            .SingleAsync(t => t.Id == ticket.Id);

        Assert.That(saved.Visitor.Id, Is.EqualTo(visitor.Id));
        Assert.That(saved.TicketType.Id, Is.EqualTo(type.Id));
        Assert.That(saved.Visitor.BirthDate, Is.EqualTo(visitor.BirthDate));
        Assert.That(saved.TicketType.Code, Is.EqualTo(type.Code));
    }
}
