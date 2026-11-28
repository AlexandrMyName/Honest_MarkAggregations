using Microsoft.Extensions.DependencyInjection;
using IKAMark.Utils.Aggregations.ViewModels;
using IKAMark.Utils.Aggregations.Views;
using Avalonia.Markup.Xaml;
using Avalonia;
using System;
using IKAMark.Utils.Aggregations.Extentions;


namespace IKAMark.Utils.Aggregations;


public partial class App : Application
{

    public static IServiceProvider Services { get; private set; } = null!;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        Services = ConfigureServices();
    }

    private static IServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();

        services.AddServices();   // Инфраструктура: конфиг, БД, Rabbit, логи, диалоги, Excel, навигация
        services.AddScreens();    // Экраны: дескрипторы меню + регистрация вьюмоделей

        return services.BuildServiceProvider();
    }

    public override void OnFrameworkInitializationCompleted()
    {

        this.WarmUpDatabase(Services); // Прогрев фабрики подключения к базе 
        this.UseMainWindow<MainWindow, MainViewModel>(Services);

        base.OnFrameworkInitializationCompleted();
    }
}
