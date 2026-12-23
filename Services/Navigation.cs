using IKAMark.Utils.Aggregations.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;

namespace IKAMark.Utils.Aggregations.Services;

/// <summary>
/// Дескриптор экрана для меню
/// </summary>
/// <param name="Title">Заголовок пункта меню</param>
/// <param name="Description">Описание пункта меню</param>
/// <param name="ViewModelType">Тип вьюмодели экрана</param>
public record ScreenDescriptor(string Title, string Description, Type ViewModelType);

/// <summary>
/// Реестр экранов приложения. Наполняется автоматически через DI.
/// </summary>
public interface IScreenRegistry
{
    IReadOnlyList<ScreenDescriptor> Screens { get; }
}

/// <summary>
/// Реестр экранов. Конструктор получает все зарегистрированные
/// ScreenDescriptor из DI автоматически — ручное наполнение не нужно.
/// </summary>
public class ScreenRegistry : IScreenRegistry
{

    public IReadOnlyList<ScreenDescriptor> Screens { get; }

    public ScreenRegistry(IEnumerable<ScreenDescriptor> descriptors) => Screens = descriptors.ToList();
}

/// <summary>
/// Навигация между экранами. Текущая вьюмодель меняется через NavigateTo,
/// подписчики CurrentChanged (например, MainViewModel) обновляют отображение.
/// </summary>
public interface INavigationService
{
    ViewModelBase? Current { get; }
    event Action? CurrentChanged;
    void NavigateTo<TViewModel>() where TViewModel : ViewModelBase;
    void NavigateTo(Type viewModelType);
}


public class NavigationService : INavigationService
{
    private readonly IServiceProvider _provider;

    public ViewModelBase? Current { get; private set; }
    public event Action? CurrentChanged;
     
    public NavigationService(IServiceProvider provider) => _provider = provider;
     
    public void NavigateTo<TViewModel>() where TViewModel : ViewModelBase
    {
        Current = _provider.GetRequiredService<TViewModel>();
        CurrentChanged?.Invoke();
    }


    public void NavigateTo(Type viewModelType)
    {

        var vm = _provider.GetRequiredService(viewModelType) as ViewModelBase
            ?? throw new InvalidOperationException(
                $"Тип {viewModelType.Name} не является ViewModelBase. " +
                $"Проверь регистрацию экрана в AddScreens().");

        Current = vm;
        CurrentChanged?.Invoke();
    }
}
