using Microsoft.Extensions.DependencyInjection;
using IKAMark.Utils.Aggregations.Extentions;
using IKAMark.Utils.Aggregations.ViewModels;
using IKAMark.Utils.Aggregations.Services;
using IKAMark.Utils.Aggregations.Views;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Avalonia;
using System;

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
        this.WarmUpDatabase(Services); // Прогрев фабрик подключения к базе
        this.UseMainWindow<MainWindow, MainViewModel>(Services);

        var dbErrors = App.Services.GetRequiredService<IDbErrorService>();

        Dispatcher.UIThread.UnhandledException += (_, e) =>
        {
            if (dbErrors.IsDbConnectionError(e.Exception))
            {
                e.Handled = true; // не роняем приложение
                _ = dbErrors.ShowIfDbErrorAsync(e.Exception);
            }
        };

        StartServices();

        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>
    /// Стартовые загрузки: конфигурация и автоподключение устройств, партии и черновик агрегации.
    /// </summary>
    private static void StartServices()
    {
        // ── Устройства ──────────────────────────────
        var devices = Services.GetRequiredService<IDeviceService>();
        var log = Services.GetRequiredService<ILogService>();

        devices.Load();

        // Сообщения от сканеров — в общий журнал приложения (переводим в UI-поток)
        devices.DeviceLog += (level, text) =>
            Dispatcher.UIThread.Post(() =>
            {
                switch (level)
                {
                    case "error": log.Error(text); break;
                    case "warn": log.Warn(text); break;
                    default: log.Info(text); break;
                }
            });

        // Автоподключение сканера с фlagом AutoConnect — в фоне, не тормозим старт
        _ = devices.AutoConnectAsync();

        //   Агрегация: партии и черновик  
        // Сервис агрегации — singleton, его LoadAsync безопасно вызвать в фоне:
        // экран прочитает уже готовое состояние при открытии
        _ = Services.GetRequiredService<IAggregationService>().LoadAsync();
    }
}
