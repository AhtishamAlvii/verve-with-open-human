using Microsoft.Extensions.DependencyInjection;
using VERVE.Desktop.Controls.Chat;
using VERVE.Desktop.Services.Core;
using VERVE.Desktop.Services.Navigation;
using VERVE.Desktop.ViewModels;
using VERVE.Desktop.Views;

namespace VERVE.Desktop.Services;

public static class ServiceRegistration
{
    public static IServiceCollection AddVerveServices(this IServiceCollection services)
    {
        // Services
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<CoreStateService>();

        // ViewModels
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<ConversationCoreViewModel>();
        services.AddSingleton<ChatStreamViewModel>();
        services.AddSingleton<CommandBarViewModel>();

        // Windows
        services.AddSingleton<MainWindow>();

        return services;
    }
}