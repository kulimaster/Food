using Food.Application.Common.Interfaces;
using Food.Infrastructure.Persistence;
using Food.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Food.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddDbContext<AppDbContext>((sp, options) =>
            {
                var pgConfig = sp.GetRequiredService<PostgresConfig>();
                options.UseNpgsql(pgConfig.BuildConnectionString());
            });

            services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

            return services;
        }
    }
}
