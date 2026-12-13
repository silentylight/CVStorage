using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using DataAccessLayer.TableOperationsRepository;

namespace DataAccessLayer;

public static class Extensions
{
    public static IServiceCollection AddDataAccess(this IServiceCollection servicesCollection)
    {
        servicesCollection.AddScoped<IUserRepository,  UserRepository>();
        servicesCollection.AddScoped<IResumeRepository, ResumeRepository>();
        servicesCollection.AddScoped<IVacancyRepository, VacancyRepository>();
        servicesCollection.AddScoped<IApplicationRepository, ApplicationRepository>();
        servicesCollection.AddDbContext<AppContext>(x =>
        {
            x.UseSqlServer(
            "Server=tcp:127.0.0.1,1433;" +
            "User Id=SA;" +
            "Password=Admin22#;" +
            "TrustServerCertificate=True;"
            );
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