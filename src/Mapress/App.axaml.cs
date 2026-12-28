using System;
using Avalonia;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Mapress.Services;

namespace Mapress;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        Dispatcher.UIThread.UnhandledException += OnUnhandledException;

        try
        {
            LifetimeService.Current.Startup();
        }
        catch (Exception ex)
        {
            Serilog.Log.Fatal($"Application startup failed {ex}");
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        Serilog.Log.Error($"Unhandled UI thread exception: {e.Exception}");

        e.Handled = true;
    }
}