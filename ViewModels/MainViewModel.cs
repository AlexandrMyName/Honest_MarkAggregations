using IKAMark.Utils.Aggregations.Services;
using ReactiveUI;
using System;

namespace IKAMark.Utils.Aggregations.ViewModels;

public class MainViewModel : ViewModelBase
{
    private ViewModelBase? _currentPage;
    public ViewModelBase? CurrentPage
    {
        get => _currentPage;
        set => this.RaiseAndSetIfChanged(ref _currentPage, value);
    }

    public MainViewModel(INavigationService navigation) : base(navigation)
    {
        navigation.CurrentChanged += () => CurrentPage = navigation.Current;
        navigation.NavigateTo<AuthViewModel>();   // сначала вход, потом меню
    }
}
