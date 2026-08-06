using System.Collections.Generic;

namespace VERVE.Desktop.Services.Memory;

public class MemoryService : IMemoryService
{
    private readonly List<string> _history = new();

    public void Remember(string message)
    {
        _history.Add(message);
    }

    public IReadOnlyList<string> GetHistory()
    {
        return _history.AsReadOnly();
    }

    public void Clear()
    {
        _history.Clear();
    }
}