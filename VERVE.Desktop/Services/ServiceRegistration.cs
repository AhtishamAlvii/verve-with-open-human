using Microsoft.Extensions.DependencyInjection;
using VERVE.Desktop.Services.Navigation;
using VERVE.Desktop.ViewModels;
using VERVE.Desktop.Views;

namespace VERVE.Desktop.Services;

public static class ServiceRegistration
{
    public static IServiceCollection AddVerveServices(this IServiceCollection services)
    {
        services.AddSingleton<INavigationService, NavigationService>();

        services.AddSingleton<MainViewModel>();

        services.AddSingleton<MainWindow>();

        return services;
    }
}