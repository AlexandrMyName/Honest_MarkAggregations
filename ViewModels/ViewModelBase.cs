using IKAMark.Utils.Aggregations.Services;
using ReactiveUI;
using System.Reactive;

namespace IKAMark.Utils.Aggregations.ViewModels;

public abstract class ViewModelBase : ReactiveObject
{

    private INavigationService _navigation;

    public ViewModelBase(INavigationService navigation)
    {
        _navigation     = navigation;
        GoToMenuCommand = ReactiveCommand.Create(() => _navigation.NavigateTo<MenuViewModel>());
    }
     
    public ReactiveCommand<Unit, Unit> GoToMenuCommand { get; }
}
