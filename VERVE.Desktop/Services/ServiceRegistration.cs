using Microsoft.Extensions.DependencyInjection;
using System.Windows.Forms.Design;
using VERVE.Desktop.Controls.Chat;
using VERVE.Desktop.Services.AI;
using VERVE.Desktop.Services.Animation;
using VERVE.Desktop.Services.Core;
using VERVE.Desktop.Services.Navigation;
using VERVE.Desktop.ViewModels;
using VERVE.Desktop.Views;
using VERVE.Desktop.Services.Memory;

namespace VERVE.Desktop.Services;

public static class ServiceRegistration
{
    public static IServiceCollection AddVerveServices(this IServiceCollection services)
    {
        // Services
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<CoreStateService>();
        services.AddSingleton<AnimationService>();
        services.AddSingleton<CoreAnimationService>();
        services.AddSingleton<IAIService, AIService>();
        services.AddSingleton<IMemoryService, MemoryService>();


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