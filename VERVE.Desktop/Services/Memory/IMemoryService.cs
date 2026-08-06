using System.Collections.Generic;

namespace VERVE.Desktop.Services.Memory;

public interface IMemoryService
{
    void Remember(string message);

    IReadOnlyList<string> GetHistory();

    void Clear();
}