using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using ZOOZoo.Application.Abstractions;
using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Queries.Repositories;
using ZOOZoo.Controllers;

namespace ZOOZoo.Tests.WebApi;

// Контроллер указывает на сборку с точкой входа приложения.
public sealed class TestWebApplicationFactory : WebApplicationFactory<AnimalsController>
{
    public static readonly DateTime Now = new(2026, 6, 15, 11, 0, 0, DateTimeKind.Utc);

    public Mock<IAnimalRepository> Animals { get; } = new();
    public Mock<IZoneRepository> Zones { get; } = new();
    public Mock<IEmployeeRepository> Employees { get; } = new();
    public Mock<IVisitorRepository> Visitors { get; } = new();
    public Mock<ITicketRepository> Tickets { get; } = new();
    public Mock<ITicketTypeRepository> TicketTypes { get; } = new();
    public Mock<IFoodRepository> Foods { get; } = new();
    public Mock<IZoneQueryRepository> ZoneQueries { get; } = new();
    public Mock<IFoodQueryRepository> FoodQueries { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Production");
        builder.UseSetting("ConnectionStrings:DefaultConnection", "Host=127.0.0.1;Port=1;Database=unused");
        builder.ConfigureTestServices(services =>
        {
            services.AddDataProtection().UseEphemeralDataProtectionProvider();
            services.AddSingleton(Mock.Of<IClock>(clock => clock.Now == Now));
            services.AddSingleton(Animals.Object);
            services.AddSingleton(Zones.Object);
            services.AddSingleton(Employees.Object);
            services.AddSingleton(Visitors.Object);
            services.AddSingleton(Tickets.Object);
            services.AddSingleton(TicketTypes.Object);
            services.AddSingleton(Foods.Object);
            services.AddSingleton(ZoneQueries.Object);
            services.AddSingleton(FoodQueries.Object);
        });
    }
}
