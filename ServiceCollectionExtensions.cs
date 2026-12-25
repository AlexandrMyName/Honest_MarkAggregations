using IKAMark.Utils.Aggregations.Abstractions;
using IKAMark.Utils.Aggregations.Data;
using IKAMark.Utils.Aggregations.Data.Repositories; 
using IKAMark.Utils.Aggregations.Extentions;
using IKAMark.Utils.Aggregations.Mapping;
using IKAMark.Utils.Aggregations.Models;
using IKAMark.Utils.Aggregations.Services;
using IKAMark.Utils.Aggregations.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using rabbit_lib.Core; 
using Refit;
using System;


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

         
        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<ProductsProfiler>();  // Профайл товаров
        });

        // Конфигурация  
        services.AddSingleton<IConfiguration>(_ => new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appSettings.json", optional: false, reloadOnChange: false)
            .Build());

        services.AddSingleton<IAppConfiguration, AppConfiguration>();
        services.AddSingleton<IConnectionSettingsProvider, ConnectionSettingsProvider>();

        // БД: фабрики читают строку из провайдера на каждый контекст,
        // поэтому изменения с экрана настроек применяются без перезапуска 
        services.AddDbContextFactory<AppDbContext>((sp, options) => {
            var configuration = sp.GetRequiredService<IConfiguration>();
            var connections = sp.GetRequiredService<IConnectionSettingsProvider>();
            options.UseNpgsql(connections.BuildMainDbConnectionString(configuration));
        });

        services.AddDbContextFactory<UsersDbContext>((sp, options) => {
            var configuration = sp.GetRequiredService<IConfiguration>();
            options.UseNpgsql(configuration.GetConnectionString("UsersDb"));
        });

        // Репозитории 
        services.AddSingleton<IProductRepository,     ProductRepository>();     // ВРЕМЕННЫЙ!!! Репозиторий товаров ProductRepository 
        services.AddSingleton<IAggregationRepository, AggregationRepository>(); // ВРЕМЕННЫЙ!!! Репозиторий товаров AggregationRepository 
        services.AddSingleton<IUserRepository,     UserRepository>();           // ВРЕМЕННЫЙ!!! Репозиторий товаров UserRepository 
        services.AddSingleton<IPartyRepository,    PartyRepository>();          // ВРЕМЕННЫЙ!!! Репозиторий товаров PartyRepository 
        services.AddSingleton<ISSCCRepository,     SsccRepository>();           // ВРЕМЕННЫЙ!!! Репозиторий товаров SsccRepository 
        services.AddSingleton<IDocumentRepository, JsonDocumentRepository>();   // ВРЕМЕННЫЙ!!! Репозиторий товаров Json документов 

        // Брокер 
        services.AddSingleton<RabbitBackService>(sp => { 
            var rabbit = sp.GetRequiredService<IAppConfiguration>().Rabbit;
            return new RabbitBackService(rabbit.Host, rabbit.Port);
        });

        // Сервисы данных и ошибок  
        services.AddSingleton<IDbErrorService, DbErrorService>();

        // Инфраструктура UI  
        services.AddSingleton<ILogService,    LogService>();
        services.AddSingleton<IDialogService, DialogService>();

        // Устройства: сканеры (позже принтеры и камеры)  
        // services.AddSingleton<IGroupCameraAggregationService, Camera_GroupAggregationOfDmFunction>(); // TODO рефакторинг. Групповая функция агрегирования из IKAMark

        services.AddSingleton<IProductService, ProductService>();
        services.AddSingleton<IDeviceStore,    DeviceConfigStore>();
        services.AddSingleton<ILabelTemplateService, LabelTemplateService>();
        services.AddSingleton<IPrinterService, PrinterService>();
        services.AddSingleton<IDeviceService,  DeviceService>();
        services.AddSingleton<IDeviceEditor,   DeviceEditor>();

        // 7. Бизнес-логика
        services.AddSingleton<IExcelExportService, ExcelExportService>();
        services.AddSingleton<IPartyService, PartyService>();
        
        // 7.1 Агрегация: код короба (заглушка вместо сервера), принтер (заглушка), сервис агрегации  
        //services.AddSingleton<IBoxCodeProvider, BoxCodeProviderStub>(); 
        services.AddSingleton<IAggregationService, AggregationService>(); 
        services.AddSingleton<ICodeImageGenerator, CodeImageGenerator>(); // Генерация кодов GS1 DataMatrix / CodeBar GS 128

        services.AddRefitClient<IHonestSignApi>(new RefitSettings{
            ContentSerializer = new SystemTextJsonContentSerializer(),
        }).ConfigureHttpClient((sp, c) => {
            var configuration = sp.GetRequiredService<IConfiguration>();
            var connections   = sp.GetRequiredService<IConnectionSettingsProvider>(); 
            c.BaseAddress     = new Uri(connections.BuildHonestSignBaseUrl(configuration));
            c.Timeout         = TimeSpan.FromSeconds(180);
        });

        services.AddSingleton<IHonestSignClient, HonestSignClient>();
        
        // Навигация и корневые вьюмодели  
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
        services.AddScreen<ImportViewModel>("📥 ЗАГРУЗКА", "Импорт из .txt файлов");          // Загрузка агрегаций из файла и возможность отправки в Честный Знак отчётов 
        services.AddScreen<ExportViewModel>("📤 ВЫГРУЗКА", "Экспорт в Excel с фильтром");     // Выгрузка агрегации из БД в Excel файл 
        services.AddScreen<SettingsViewModel>("⚙ НАСТРОЙКИ", "Подключения к сервисам и БД"); // Настройки приложения (подключения к БД, HonestSign) 
        services.AddScreen<DevicesViewModel>("📟 УСТРОЙСТВА", "Сканеры, принтеры, камеры");   // Добавление и конфигурирование устройств
        services.AddScreen<AggregationViewModel>("🏭 АГРЕГИРОВАНИЕ", "Партии, сканирование, печать кода");  // Агрегирование с помощью ручного сканера и камеры тех. зрения (Создание наборов, КИГУ, 
        services.AddScreen<LabelEditorViewModel>("🏷 ЭТИКЕТКИ", "Шаблоны этикеток и привязка к принтерам"); // Этикетки - шаблоны 
        services.AddScreen<IdentificationViewModel>("🔍 Идентификация", "Поиск в ЧЗ и расформировывание"); // Идентификация кодов маркировки (запрос в Ч.З.) Создание документа для отправки в Ч.З. (Расформировывание) 
        return services;
    }
}