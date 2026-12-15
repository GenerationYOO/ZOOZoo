using System.Net;
using Moq;
using ZOOZoo.Application.Queries.Services;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Tests.WebApi;

public class ZonesApiTests : ApiTestBase
{
    [Test]
    public async Task Get_FilteredZones_BindsQueryAndReturnsOpeningHours()
    {
        var query = new GetZonesQuery(SearchName: "Park", IsAvailable: true, AccessPolicy: AccessPolicy.Open);
        var zone = new ZoneReadModel(2, "Park", null, true, 6, AccessLevel.Basic, AccessPolicy.Open,
            InteractionPolicy.Allowed, new TimeOnly(9, 0), new TimeOnly(18, 0));
        Api.ZoneQueries.Setup(r => r.GetListAsync(query)).ReturnsAsync(new[] { zone });

        using var response = await Client.GetAsync("zones?searchName=Park&isAvailable=true&accessPolicy=Open");

        var json = await ReadJson(response, HttpStatusCode.OK);
        Assert.That(json.GetArrayLength(), Is.EqualTo(1));
        Assert.That(json[0].GetProperty("id").GetInt32(), Is.EqualTo(2));
        Assert.That(json[0].GetProperty("name").GetString(), Is.EqualTo("Park"));
        Assert.That(json[0].GetProperty("isAvailable").GetBoolean(), Is.True);
        Assert.That(json[0].GetProperty("minVisitorAge").GetInt32(), Is.EqualTo(6));
        Assert.That(json[0].GetProperty("openingFrom").GetString(), Is.EqualTo("09:00:00"));
        Assert.That(json[0].GetProperty("openingTo").GetString(), Is.EqualTo("18:00:00"));
    }

    [Test]
    public async Task Get_InvalidAvailability_ReturnsValidationProblem()
    {
        using var response = await Client.GetAsync("zones?isAvailable=invalid");

        await AssertValidationProblem(response);
        Api.ZoneQueries.Verify(r => r.GetListAsync(It.IsAny<GetZonesQuery>()), Times.Never);
    }
}
