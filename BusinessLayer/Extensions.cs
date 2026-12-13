using BusinessLayer.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessLayer;

public static class Extensions
{
    public static IServiceCollection AddBusinessLogic(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<IRegistration, Registration>();
        serviceCollection.AddScoped<IUserLogin, UserLogin>();
        serviceCollection.AddScoped<IResumeService, ResumeService>();
        serviceCollection.AddScoped<IVacancyService, VacancyService>();
        serviceCollection.AddScoped<IApplicationService, ApplicationService>();
        return serviceCollection;
    }
}