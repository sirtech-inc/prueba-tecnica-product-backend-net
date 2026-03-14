using Infraestructure.Persistences.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infraestructure.Extensions
{
    public static class InjectionExntensions
    {
        public static IServiceCollection AddInjectionInfraestructure(this IServiceCollection services, IConfiguration configuration)
        {
            var assembly = typeof(RetoContext).Assembly.FullName;

            services.AddDbContext<RetoContext>(
                options => options.UseSqlServer(
                    configuration.GetConnectionString("RETROConnection"), b => b.MigrationsAssembly(assembly)), ServiceLifetime.Transient
                
            );

            return services;
        }
    }
}
