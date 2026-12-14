using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Queries.Repositories;
using ZOOZoo.Infrastructure.Repositories;

namespace ZOOZoo.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            string connectionString)
        {
            services.AddDbContext<ZooDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddScoped<IAnimalRepository, AnimalRepository>();
            services.AddScoped<IVisitorRepository, VisitorRepository>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IZoneRepository, ZoneRepository>();
            services.AddScoped<ISpeciesRepository, SpeciesRepository>();
            services.AddScoped<ITicketTypeRepository, TicketTypeRepository>();
            services.AddScoped<ITicketRepository, TicketRepository>();
            services.AddScoped<IFoodRepository, FoodRepository>();

            services.AddScoped<IAnimalQueryRepository, AnimalQueryRepository>();
            services.AddScoped<IZoneQueryRepository, ZoneQueryRepository>();
            services.AddScoped<IEmployeeQueryRepository, EmployeeQueryRepository>();
            services.AddScoped<IVisitorQueryRepository, VisitorQueryRepository>();
            services.AddScoped<ITicketTypeQueryRepository, TicketTypeQueryRepository>();
            services.AddScoped<IFoodQueryRepository, FoodQueryRepository>();

            return services;
        }
    }
}
