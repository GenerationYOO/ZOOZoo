using Microsoft.Extensions.DependencyInjection;
using ZOOZoo.Application.Abstractions;
using ZOOZoo.Application.Services;

namespace ZOOZoo.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddSingleton(TimeProvider.System);
            services.AddSingleton<IClock, SystemClock>();

            services.AddScoped<CreateAnimalService>();
            services.AddScoped<MoveAnimalService>();
            services.AddScoped<CreateVisitorService>();

            services.AddScoped<CreateTicketService>();
            services.AddScoped<CheckAccessService>();
            services.AddScoped<CheckInteractionService>();
            services.AddScoped<CreateEmployeeService>();

            return services;
        }
    }
}
