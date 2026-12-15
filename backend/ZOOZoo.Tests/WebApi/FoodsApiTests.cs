using System.Net;
using Moq;
using ZOOZoo.Application.Queries.Services;
using ZOOZoo.Domain.Domain.Enums;

namespace ZOOZoo.Tests.WebApi;

public class FoodsApiTests : ApiTestBase
{
    [Test]
    public async Task Get_FilteredFoods_BindsCategoryAndReturnsVitamins()
    {
        var query = new GetFoodsQuery(Category: FoodCategory.Meat, IsAvailable: true);
        var food = new FoodReadModel(6, "Мясо", null, FoodCategory.Meat, FoodUnit.Kilogram, ["B6", "B12"], true);
        Api.FoodQueries.Setup(r => r.GetListAsync(query)).ReturnsAsync(new[] { food });

        using var response = await Client.GetAsync("foods?category=Meat&isAvailable=true");

        var json = await ReadJson(response, HttpStatusCode.OK);
        Assert.That(json.GetArrayLength(), Is.EqualTo(1));
        Assert.That(json[0].GetProperty("id").GetInt32(), Is.EqualTo(6));
        Assert.That(json[0].GetProperty("name").GetString(), Is.EqualTo("Мясо"));
        Assert.That(json[0].GetProperty("foodCategory").GetInt32(), Is.EqualTo((int)FoodCategory.Meat));
        Assert.That(json[0].GetProperty("foodUnit").GetInt32(), Is.EqualTo((int)FoodUnit.Kilogram));
        var vitamins = json[0].GetProperty("vitamins").EnumerateArray().Select(v => v.GetString());
        Assert.That(vitamins, Is.EqualTo(new[] { "B6", "B12" }));
    }

    [Test]
    public async Task Get_UnknownCategory_ReturnsValidationProblem()
    {
        using var response = await Client.GetAsync("foods?category=unknown");

        await AssertValidationProblem(response);
        Api.FoodQueries.Verify(r => r.GetListAsync(It.IsAny<GetFoodsQuery>()), Times.Never);
    }
}
