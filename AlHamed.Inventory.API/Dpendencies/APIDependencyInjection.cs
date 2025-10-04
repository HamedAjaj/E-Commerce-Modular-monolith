using AlHamed.Inventory.Application.Dpendencies;
using AlHamed.Inventory.Infrastructure.Dpendencies;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlHamed.Inventory.API.Dpendencies
{
    public static class APIDependencyInjection
    {
        public static IServiceCollection AddInventoryModule(this IServiceCollection services, IConfiguration configuration)
        {
            // Application Layer (MediatR, FluentValidation, etc.)
            services.AddInventoryApplication();
            services.AddInventoryInfrastructure(configuration);
            return services; 
        }
    }
}
