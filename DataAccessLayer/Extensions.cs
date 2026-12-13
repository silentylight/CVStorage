using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using DataAccessLayer.TableOperationsRepository;
using Microsoft.Extensions.Configuration;

namespace DataAccessLayer;

public static class Extensions
{
    public static IServiceCollection AddDataAccess(this IServiceCollection servicesCollection, IConfiguration configuration)
    {
        servicesCollection.AddScoped<IUserRepository,  UserRepository>();
        servicesCollection.AddScoped<IResumeRepository, ResumeRepository>();
        servicesCollection.AddScoped<IVacancyRepository, VacancyRepository>();
        servicesCollection.AddScoped<IApplicationRepository, ApplicationRepository>();
        servicesCollection.AddDbContext<AppContext>(x =>
        {
            x.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            // Connection string will be taken from environment variable
        });
        return servicesCollection;
    }

    public static void MigrateDatabase(this IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppContext>();

            db.Database.Migrate();
        }
}