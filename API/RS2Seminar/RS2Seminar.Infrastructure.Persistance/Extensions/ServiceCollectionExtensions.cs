using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RS2Seminar.Infrastructure.Persistance.Contexts;
using Microsoft.EntityFrameworkCore;

namespace RS2Seminar.Infrastructure.Persistance.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void RegisterInfrastructurePersistenceDependencies(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("FindAPersonalTrainer"));
            });

            // services
        }
    }
}
