using Microsoft.EntityFrameworkCore;
using ZOOZoo.Domain.Enums;
using ZOOZoo.Infrastructure.Repositories;

namespace ZOOZoo.Tests.Infrastructure;

public class ConcurrencyTests : DatabaseTestBase
{
    [Test]
    public async Task FeedAnimal_StaleUpdate_ThrowsAndPreservesFirstFeeding()
    {
        await using var seed = CreateContext();
        var animal = await AddAnimalAsync(seed);

        await using var firstContext = CreateContext();
        await using var secondContext = CreateContext();
        var first = new AnimalRepository(firstContext);
        var second = new AnimalRepository(secondContext);

        // Оба сотрудника прочитали одну версию до первого сохранения.
        var firstAnimal = await first.GetByIdAsync(animal.Id);
        var secondAnimal = await second.GetByIdAsync(animal.Id);
        firstAnimal!.Feed(FoodType.Carnivore, Now);
        secondAnimal!.Feed(FoodType.Carnivore, Now.AddMinutes(15));

        await first.UpdateAsync(firstAnimal);
        await first.SaveChangesAsync();
        await second.UpdateAsync(secondAnimal);

        Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => second.SaveChangesAsync());

        await using var read = CreateContext();
        var saved = await new AnimalRepository(read).GetByIdAsync(animal.Id);
        Assert.That(saved!.LastFedAt, Is.EqualTo(Now));
    }
}
