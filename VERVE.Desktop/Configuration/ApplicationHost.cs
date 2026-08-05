using Microsoft.Extensions.Hosting;
using Serilog;
using VERVE.Desktop.Services;

namespace VERVE.Desktop.Configuration;

public static class ApplicationHost
{
    public static IHost Create()
    {
        return Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder()
            .UseSerilog((context, services, configuration) =>
            {
                configuration.ReadFrom.Configuration(context.Configuration);
            })
            .ConfigureServices((context, services) =>
            {
                services.AddVerveServices();
            })
            .Build();
    }
}