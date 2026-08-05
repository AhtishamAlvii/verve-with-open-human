using Microsoft.Extensions.DependencyInjection;
using VERVE.Desktop.Services.Core;
using VERVE.Desktop.Services.Navigation;
using VERVE.Desktop.ViewModels;
using VERVE.Desktop.Views;

namespace VERVE.Desktop.Services;

public static class ServiceRegistration
{
    public static IServiceCollection AddVerveServices(this IServiceCollection services)
    {
        // Navigation
        services.AddSingleton<INavigationService, NavigationService>();

        // Core AI State
        services.AddSingleton<CoreStateService>();

        // ViewModels
        services.AddSingleton<MainViewModel>();

        // Windows
        services.AddSingleton<MainWindow>();

        return services;
    }
}