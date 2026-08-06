using System.Threading.Tasks;

namespace VERVE.Desktop.Services.AI;

public interface IAIService
{
    Task<string> ProcessAsync(string message);
}