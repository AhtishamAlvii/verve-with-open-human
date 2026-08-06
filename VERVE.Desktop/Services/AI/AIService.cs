using System;
using System.Threading.Tasks;

namespace VERVE.Desktop.Services.AI;

public class AIService : IAIService
{
    public async Task<string> ProcessAsync(string message)
    {
        await Task.Delay(500);

        message = message.Trim().ToLower();

        if (message == "hi" || message == "hello")
            return "Hello Sir! How are you today?";

        if (message.Contains("who are you"))
            return "I am VERVE, your personal AI desktop assistant.";

        if (message.Contains("time"))
            return $"Current time is {DateTime.Now:hh:mm tt}.";

        if (message.Contains("date"))
            return $"Today is {DateTime.Now:dddd, dd MMMM yyyy}.";

        if (message.Contains("thanks"))
            return "You're welcome, Sir.";

        if (message.Contains("help"))
            return "I'm ready to help. Ask me anything.";

        return $"I understand you said: \"{message}\".\n\nMy real AI engine hasn't been connected yet, but my architecture is ready.";
    }
}