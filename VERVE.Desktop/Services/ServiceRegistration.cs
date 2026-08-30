using Microsoft.Extensions.DependencyInjection;
using VERVE.Desktop.Services.AI;
using VERVE.Desktop.Services.Animation;
using VERVE.Desktop.Services.Audio;
using VERVE.Desktop.Services.Core;
using VERVE.Desktop.Services.Memory;
using VERVE.Desktop.Services.Navigation;
using VERVE.Desktop.ViewModels;
using VERVE.Desktop.Views;
using VERVE.Desktop.Services.Voice;

namespace VERVE.Desktop.Services;

public static class ServiceRegistration
{
    public static IServiceCollection AddVerveServices(
        this IServiceCollection services)
    {
        // ------------------------
        // Navigation
        // ------------------------

        services.AddSingleton<
            INavigationService,
            NavigationService>();

        // ------------------------
        // Core State
        // ------------------------

        services.AddSingleton<CoreStateService>();

        // ------------------------
        // Animation
        // ------------------------

        services.AddSingleton<AnimationService>();

        services.AddSingleton<CoreAnimationService>();

        // ------------------------
        // Audio
        // ------------------------

        services.AddSingleton<
            IAudioService,
            AudioService>();

        // ------------------------
        // Voice
        // ------------------------

        services.AddSingleton<
            IVoiceSessionService,
            VoiceSessionService>();

        services.AddSingleton<
            ISpeechRecognitionService,
            WhisperSpeechRecognitionService>();

        services.AddSingleton<
            ISpeechSynthesisService, 
            WindowsSpeechSynthesisService>();
        // ------------------------
        // AI
        // ------------------------

        services.AddSingleton<
            IAIService,
            AIService>();

        // ------------------------
        // Memory
        // ------------------------

        services.AddSingleton<
            IMemoryService,
            MemoryService>();

        // ------------------------
        // ViewModels
        // ------------------------

        services.AddSingleton<MainViewModel>();

        services.AddSingleton<
            ConversationCoreViewModel>();

        services.AddSingleton<
            ChatStreamViewModel>();

        services.AddSingleton<
            CommandBarViewModel>();

        // ------------------------
        // Main Window
        // ------------------------

        services.AddSingleton<MainWindow>();

        return services;
    }
}