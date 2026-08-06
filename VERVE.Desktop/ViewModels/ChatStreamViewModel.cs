using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace VERVE.Desktop.ViewModels;

public partial class ChatStreamViewModel : ObservableObject
{
    public ChatStreamViewModel()
    {
        AddAssistantMessage("Hello Sir! I'm ready.");
    }
    public ObservableCollection<ChatMessage> Messages { get; }
        = new();

    public void AddUserMessage(string text)
    {
        Messages.Add(new ChatMessage
        {
            Author = "YOU",
            Text = text
        });
    }

    public void AddAssistantMessage(string text)
    {
        Messages.Add(new ChatMessage
        {
            Author = "VERVE",
            Text = text
        });
    }
}

public class ChatMessage
{
    public string Author { get; set; } = "";

    public string Text { get; set; } = "";
}