using IKAMark.Utils.Aggregations.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;


namespace IKAMark.Utils.Aggregations.Extentions;


public static class ScreenRegistryExtensions
{
    /// <summary>
    /// Регистрирует экран: дескриптор для меню + вьюмодель как singleton.
    /// </summary>
    public static IServiceCollection AddScreen<TViewModel>(
        this IServiceCollection services,
        string title,
        string description) where TViewModel : class
    {
        var vmType = typeof(TViewModel);

        services.AddSingleton(sp => new ScreenDescriptor(title, description, vmType));

        // Регистрация самой вьюмодели. 
        // Реализация просто вызывает DescribeScreen<TViewModel>(title, description) —
        // дубликаты исключены на уровне компиляции: один экран — один вызов.
        services.TryAddSingleton<TViewModel>(); 
        return services;
    }
}

