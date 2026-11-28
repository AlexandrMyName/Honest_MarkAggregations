using IKAMark.Utils.Aggregations.Services;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.Reactive;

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

    private readonly INavigationService _navigation;
    private readonly IAuthService _auth;

    public MenuViewModel(IScreenRegistry registry, INavigationService navigation, IAuthService authService) : base(navigation)
    {

        _navigation = navigation;
        _auth       = authService;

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

        LogoutCommand = ReactiveCommand.Create(Logout);
    }

    public ReactiveCommand<Unit, Unit> LogoutCommand { get; }



    public string CurrentUserName
    {
        get
        {
            if (_auth.CurrentUser is null) return string.Empty;

            var fullName = $"{_auth.CurrentUser.Surname} {_auth.CurrentUser.Name}".Trim();
            return string.IsNullOrWhiteSpace(fullName) ? _auth.CurrentUser.Login : fullName;
        }
    }

    public string CurrentUserInitials
    {
        get
        {
            if (_auth.CurrentUser is null) return string.Empty;

            var surname = _auth.CurrentUser.Surname?.Trim();
            var name = _auth.CurrentUser.Name?.Trim();

            if (string.IsNullOrWhiteSpace(surname)) return LoginInitials(_auth.CurrentUser.Login);
            return $"{char.ToUpper(surname[0])}{(string.IsNullOrWhiteSpace(name) ? ' ' : char.ToUpper(name[0]))}".Trim();
        }
    }

    private static string LoginInitials(string login)
    {
        var parts = login.Split(new[] { '.', '_' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length >= 2) return $"{char.ToUpper(parts[0][0])}{char.ToUpper(parts[1][0])}";
        return login.Length > 0 ? char.ToUpper(login[0]).ToString() : string.Empty;
    }


    private int _columns = 3;

    /// <summary>
    /// Число колонок сетки карточек — пересчитывается от ширины окна
    /// </summary>
    public int Columns
    {
        get => _columns;
        private set => this.RaiseAndSetIfChanged(ref _columns, value);
    }

    public ObservableCollection<MenuItemViewModel> Items { get; } = new();

    private void Logout()
    {
        _auth.Logout();
        _navigation.NavigateTo<AuthViewModel>();   // тот же navigation, что у тебя уже используется
    }

    /// <summary>
    /// Вызывается из code-behind при изменении ширины окна.
    /// Одна карточка «стоит» ~330px — столько и влезает колонок.
    /// </summary>
    public void UpdateColumns(double width)
    {
        Columns = (int)Math.Clamp(Math.Floor(width / 330.0), 1, 4);
    }
}
