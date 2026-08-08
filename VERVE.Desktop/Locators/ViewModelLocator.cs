using Microsoft.Extensions.DependencyInjection;
using VERVE.Desktop.ViewModels;

namespace VERVE.Desktop.Locators;

public class ViewModelLocator
{
    public MainViewModel Main =>
        App.Services.GetRequiredService<MainViewModel>();

    public ConversationCoreViewModel ConversationCore =>
        App.Services.GetRequiredService<ConversationCoreViewModel>();

    public ChatStreamViewModel Chat =>
        App.Services.GetRequiredService<ChatStreamViewModel>();

    public CommandBarViewModel CommandBar =>
        App.Services.GetRequiredService<CommandBarViewModel>();
}