using IKAMark.Utils.Aggregations.Data;
using IKAMark.Utils.Aggregations.Data.Repositories;
using IKAMark.Utils.Aggregations.Services;
using IKAMark.Utils.Aggregations.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using rabbit_lib.Core;
using System;

namespace IKAMark.Utils.Aggregations;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Инфраструктура приложения: конфигурация, БД, брокер, сервисы UI и навигация.
    /// Экраны сюда не входят — они в AddScreens().
    /// </summary>
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        // Конфигурация
        services.AddSingleton<IAppConfiguration, AppConfiguration>();
        services.AddSingleton<IConfiguration>(_ => new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build());

        // БД: рабочая база агрегаций и отдельная база Users
        services.AddDbContextFactory<AppDbContext>((sp, options) =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();
            options.UseNpgsql(configuration.GetConnectionString("MainDb"));
        });

        services.AddDbContextFactory<UsersDbContext>((sp, options) =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();
            options.UseNpgsql(configuration.GetConnectionString("UsersDb"));
        });

        // Репозитории
        services.AddSingleton<IAggregationRepository, AggregationRepository>();
        services.AddSingleton<IUserRepository, UserRepository>();

        // Авторизация
        services.AddSingleton<IAuthService, AuthService>();
        services.AddTransient<AuthViewModel>();

        // Rabbit
        services.AddSingleton<RabbitBackService>(sp =>
        {
            var rabbit = sp.GetRequiredService<IAppConfiguration>().Rabbit;
            return new RabbitBackService(rabbit.Host, rabbit.Port);
        });

        // Инфраструктура UI
        services.AddSingleton<ILogService, LogService>();
        services.AddSingleton<IDialogService, DialogService>();

        // Бизнес-логика
        services.AddSingleton<IExcelExportService, ExcelExportService>();

        // Навигация
        services.AddSingleton<ScreenRegistry>();
        services.AddSingleton<IScreenRegistry>(sp => sp.GetRequiredService<ScreenRegistry>());
        services.AddSingleton<INavigationService, NavigationService>();

        // Корневые вьюмодели (не экранные: меню и навигатор)
        services.AddSingleton<MenuViewModel>();
        services.AddSingleton<MainViewModel>();

        return services;
    }

    /// <summary>
    /// ЕДИНСТВЕННОЕ место, где перечисляются экраны приложения.
    /// Новый экран = две строки здесь + пара файлов ViewModel/View.
    /// </summary>
    public static IServiceCollection AddScreens(this IServiceCollection services)
    {
        services.AddSingleton(sp => new ScreenDescriptor("📥 ЗАГРУЗКА", "Импорт из .txt файлов", typeof(ImportViewModel)));
        services.AddSingleton(sp => new ScreenDescriptor("📤 ВЫГРУЗКА", "Экспорт в Excel с фильтром", typeof(ExportViewModel)));

        services.AddSingleton<ImportViewModel>();
        services.AddSingleton<ExportViewModel>();

        return services;
    }
}
