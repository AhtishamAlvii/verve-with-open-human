using Serilog;
using VERVE.Desktop.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Windows;
using VERVE.Desktop.Views;

namespace VERVE.Desktop;

public partial class App : Application
{
    public static IHost Host { get; private set; } = null!;

    // NEW
    public static IServiceProvider Services => Host.Services;

    protected override void OnStartup(StartupEventArgs e)
    {
        DispatcherUnhandledException += App_DispatcherUnhandledException;

        base.OnStartup(e);

        Host = ApplicationHost.Create();

        Log.Information("========== VERVE Started ==========");

        var mainWindow = Services.GetRequiredService<MainWindow>();

        mainWindow.Show();
    }

    private void App_DispatcherUnhandledException(
        object sender,
        System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
    {
        Log.Error(e.Exception, "Unhandled exception");

        MessageBox.Show(
            "An unexpected error occurred.\n\nCheck the log file for details.",
            "VERVE",
            MessageBoxButton.OK,
            MessageBoxImage.Error);

        e.Handled = true;
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (Host != null)
            await Host.StopAsync();

        Host.Dispose();

        base.OnExit(e);
    }
}