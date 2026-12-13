using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Application.Queries.Services;
using ZOOZoo.Application.Services;

namespace ZOOZoo.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<CreateAnimalService>();
            services.AddScoped<MoveAnimalService>();
            services.AddScoped<CreateVisitorService>();

            services.AddScoped<CreateTicketService>();
            services.AddScoped<CheckAccessService>();
            services.AddScoped<CheckInteractionService>();
            services.AddScoped<CreateEmployeeService>();
            services.AddScoped<CheckEmployeeOperationService>();
            services.AddScoped<ChangeEmployeeRoleService>();
            services.AddScoped<FeedAnimalService>();

            services.AddScoped<GetAnimalsQueryService>();
            services.AddScoped<GetZonesQueryService>();
            services.AddScoped<GetEmployeesQueryService>();
            services.AddScoped<GetVisitorsQueryService>();
            services.AddScoped<GetTicketTypesQueryService>();
            services.AddScoped<GetFoodsQueryService>();

            return services;
        }
    }
}
