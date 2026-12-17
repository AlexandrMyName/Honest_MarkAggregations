 
// using IKAMark.Utils.Aggregations.Core.CameraFunctions;
 
using IKAMark.Utils.Aggregations.Data.Repositories;
using Microsoft.Extensions.DependencyInjection;
using IKAMark.Utils.Aggregations.Abstractions;
using IKAMark.Utils.Aggregations.ViewModels;
using IKAMark.Utils.Aggregations.Services;
using Microsoft.Extensions.Configuration;
using IKAMark.Utils.Aggregations.Models;
using IKAMark.Utils.Aggregations.Data;
using Microsoft.EntityFrameworkCore;
using rabbit_lib.Core; 
using System;
using Refit;


namespace IKAMark.Utils.Aggregations;


public static class ServiceCollectionExtensions
{

    /// <summary>
    /// Инфраструктура приложения: конфигурация, БД, брокер, репозитории, сервисы.
    /// Экраны сюда не входят — они в AddScreens().
    ///
    /// Порядок секций:
    ///   1. Конфигурация и настройки подключений
    ///   2. БД (фабрики контекстов)
    ///   3. Репозитории
    ///   4. Брокер (Rabbit)
    ///   5. Сервисы данных и ошибок
    ///   6. Инфраструктура UI (логи, диалоги, устройства)
    ///   7. Бизнес-логика (экспорт, партии, агрегация, HonestSign)
    ///   8. Навигация и корневые вьюмодели
    /// </summary>
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        // 1. Конфигурация  
        services.AddSingleton<IConfiguration>(_ => new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appSettings.json", optional: false, reloadOnChange: false)
            .Build());

        services.AddSingleton<IAppConfiguration, AppConfiguration>();
        services.AddSingleton<IConnectionSettingsProvider, ConnectionSettingsProvider>();

        // 2. БД: фабрики читают строку из провайдера на каждый контекст,
        // поэтому изменения с экрана настроек применяются без перезапуска ──
        services.AddDbContextFactory<AppDbContext>((sp, options) =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();
            var connections = sp.GetRequiredService<IConnectionSettingsProvider>();
            options.UseNpgsql(connections.BuildMainDbConnectionString(configuration));
        });

        services.AddDbContextFactory<UsersDbContext>((sp, options) =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();
            options.UseNpgsql(configuration.GetConnectionString("UsersDb"));
        });

        // 3. Репозитории  
        services.AddSingleton<IAggregationRepository, AggregationRepository>();
        services.AddSingleton<IUserRepository, UserRepository>();
        services.AddSingleton<IPartyRepository, PartyRepository>();
        services.AddSingleton<ISSCCRepository, SsccRepository>();

        // 4. Брокер  
        services.AddSingleton<RabbitBackService>(sp =>
        {
            var rabbit = sp.GetRequiredService<IAppConfiguration>().Rabbit;
            return new RabbitBackService(rabbit.Host, rabbit.Port);
        });

        // 5. Сервисы данных и ошибок  
        services.AddSingleton<IDbErrorService, DbErrorService>();

        // 6. Инфраструктура UI  
        services.AddSingleton<ILogService, LogService>();
        services.AddSingleton<IDialogService, DialogService>();

        // 6.1 Устройства: сканеры (позже принтеры и камеры)  
        // services.AddSingleton<IGroupCameraAggregationService, Camera_GroupAggregationOfDmFunction>(); // TODO рефакторинг. Групповая функция агрегирования из IKAMark
        
        services.AddSingleton<IDeviceStore, DeviceConfigStore>();
        services.AddSingleton<ILabelTemplateService, LabelTemplateService>();
        services.AddSingleton<IPrinterService, PrinterService>();
        services.AddSingleton<IDeviceService, DeviceService>();
        services.AddSingleton<IDeviceEditor, DeviceEditor>();

        // 7. Бизнес-логика
        services.AddSingleton<IExcelExportService, ExcelExportService>();
        services.AddSingleton<IPartyService, PartyService>();
      


        // 7.1 Агрегация: код короба (заглушка вместо сервера), принтер (заглушка), сервис агрегации  
        //services.AddSingleton<IBoxCodeProvider, BoxCodeProviderStub>(); 
        services.AddSingleton<IAggregationService, AggregationService>(); 
        services.AddSingleton<ICodeImageGenerator, CodeImageGenerator>(); // Генерация кодов GS1 DataMatrix / CodeBar GS 128

        services.AddRefitClient<IHonestSignApi>(new RefitSettings
        {
            ContentSerializer = new SystemTextJsonContentSerializer(),
        })
        .ConfigureHttpClient((sp, c) =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();
            var connections = sp.GetRequiredService<IConnectionSettingsProvider>();

            c.BaseAddress = new Uri(connections.BuildHonestSignBaseUrl(configuration));
            c.Timeout = TimeSpan.FromSeconds(180);
        });

        services.AddSingleton<IHonestSignClient, HonestSignClient>();
        
        // 8. Навигация и корневые вьюмодели  
        services.AddSingleton<ScreenRegistry>();
        services.AddSingleton<IScreenRegistry>(sp => sp.GetRequiredService<ScreenRegistry>());
        services.AddSingleton<INavigationService, NavigationService>();

        // Корневые вьюмодели (не экранные: меню и навигатор)
        services.AddSingleton<MenuViewModel>();
        services.AddSingleton<MainViewModel>();

        // Авторизация
        services.AddSingleton<IAuthService, AuthService>();
        services.AddTransient<AuthViewModel>();

        return services;
    }

    /// <summary>
    /// ЕДИНСТВЕННОЕ место, где перечисляются экраны приложения.
    /// Новый экран = две строки здесь + пара файлов ViewModel/View:
    ///   1) ScreenDescriptor в списке ниже;
    ///   2) AddSingleton самого вьюмодели.
    /// </summary>
    public static IServiceCollection AddScreens(this IServiceCollection services)
    {
        // Дескрипторы для меню
        services.AddSingleton(sp => new ScreenDescriptor("📥 ЗАГРУЗКА", "Импорт из .txt файлов",        typeof(ImportViewModel)));
        services.AddSingleton(sp => new ScreenDescriptor("📤 ВЫГРУЗКА", "Экспорт в Excel с фильтром",   typeof(ExportViewModel)));
        services.AddSingleton(sp => new ScreenDescriptor("⚙ НАСТРОЙКИ", "Подключения к сервисам и БД", typeof(SettingsViewModel)));
        services.AddSingleton(sp => new ScreenDescriptor("📟 УСТРОЙСТВА", "Сканеры, принтеры, камеры",  typeof(DevicesViewModel)));
        services.AddSingleton(sp => new ScreenDescriptor("🏭 АГРЕГИРОВАНИЕ", "Партии, сканирование, печать кода" , typeof(AggregationViewModel)));
        services.AddSingleton(sp => new ScreenDescriptor("🏷 ЭТИКЕТКИ", "Шаблоны этикеток и привязка к принтерам", typeof(LabelEditorViewModel)));
         
        // Вьюмодели экранов
        services.AddSingleton<ImportViewModel>();
        services.AddSingleton<ExportViewModel>();
        services.AddSingleton<SettingsViewModel>();
        services.AddSingleton<DevicesViewModel>();
        services.AddSingleton<AggregationViewModel>();
        services.AddSingleton<LabelEditorViewModel>();

        return services;
    }
}
