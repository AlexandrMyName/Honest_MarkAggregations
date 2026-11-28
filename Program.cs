using Avalonia.ReactiveUI;
using Avalonia;
using System;


namespace IKAMark.Utils.Aggregations;


sealed class Program
{
 
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect() 
            .WithInterFont()
            .LogToTrace()
            .UseReactiveUI( );
} 