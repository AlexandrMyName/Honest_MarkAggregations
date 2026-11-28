using IKAMark.Utils.Aggregations.Services;
using System.Collections.ObjectModel;
using System.Reactive;
using ReactiveUI;
using System;

namespace IKAMark.Utils.Aggregations.ViewModels;
 
/// <summary>
/// Пункт меню для биндинга 
/// </summary>
public class MenuItemViewModel
{
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public ReactiveCommand<Unit, Unit> OpenCommand { get; init; } = null!;
}


public class MenuViewModel : ViewModelBase
{

    public ObservableCollection<MenuItemViewModel> Items { get; } = new();

    public MenuViewModel(IScreenRegistry registry, INavigationService navigation) : base(navigation)
    {
        foreach (var screen in registry.Screens)
        {
            Items.Add(new MenuItemViewModel
            {
                Title = screen.Title,
                Description = screen.Description,
                OpenCommand = ReactiveCommand.Create(() =>
                    navigation.NavigateTo(screen.ViewModelType)),
            });
        }
    }
}
