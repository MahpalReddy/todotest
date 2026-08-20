using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using Todo.Infrastucture.Persistance.Entities;

namespace Todo.API
{
    public static class DependencyInjection
    {
        public static   IServiceCollection AddInfrastructure(this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionstring = configuration.GetConnectionString("DatabaseConnection");

            services.AddDbContext<TodoAppDbContext>(options =>
            {
                options.UseSqlServer(connectionstring);
            });

            return services;
        }
    }
}
