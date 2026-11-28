using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using IKAMark.Utils.Aggregations.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.Extentions;


public static class ApplicationServiceExtensions
{
    /// <summary>
    /// Универсальная привязка главного окна к вьюмодели из DI
    /// </summary>
    public static void UseMainWindow<TWindow, TViewModel>(
        this Application application,
        IServiceProvider services)
        where TWindow : Window, new()
        where TViewModel : class
    {
        if (application.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new TWindow
            {
                DataContext = services.GetRequiredService<TViewModel>(),
            };
        }
    }

    /// <summary>
    /// Прогрев базы в фоне: построение EF-модели, JIT провайдера и открытие
    /// соединения из пула. Вызывается при старте приложения, чтобы первый
    /// запрос пользователя выполнялся без «холодной» задержки.
    /// Ошибки не пробрасываются — база может быть временно недоступна.
    /// </summary>
    public static void WarmUpDatabase(this Application application, IServiceProvider services)
    {
        _ = Task.Run(async () =>
        {
            try
            {
                await using var db = await services
                    .GetRequiredService<IDbContextFactory<AppDbContext>>()
                    .CreateDbContextAsync();

                await db.Database.OpenConnectionAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Прогрев БД не удался: {ex.Message}");
            }
        });
    }
}
