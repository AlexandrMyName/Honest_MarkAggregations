using IKAMark.Utils.Aggregations.Services;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reactive;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.ViewModels;


public class AuthViewModel : ViewModelBase
{

    private static readonly string RememberFilePath =
        Path.Combine(AppContext.BaseDirectory, "Configs", "remembered_login.json");
     
    public AuthViewModel(IAuthService auth, INavigationService navigation) : base(navigation)
    {
        _navigation = navigation;
        LoadRememberedLogin();

        LoginCommand = ReactiveCommand.CreateFromTask(() => LoginAsync(auth));
    }
    public ReactiveCommand<Unit, Unit> LoginCommand { get; }
    private readonly INavigationService _navigation;
    
    private string _login = string.Empty;
    private string _password = string.Empty;
    private string? _errorText;
    private bool _isBusy;
    private bool _rememberLogin;


    public string Login
    {
        get => _login;
        set
        {
            this.RaiseAndSetIfChanged(ref _login, value);
            this.RaisePropertyChanged(nameof(CanLogin));
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            this.RaiseAndSetIfChanged(ref _password, value);
            this.RaisePropertyChanged(nameof(CanLogin));
        }
    }

    public string? ErrorText
    {
        get => _errorText;
        set => this.RaiseAndSetIfChanged(ref _errorText, value);
    }

    public bool RememberLogin
    {
        get => _rememberLogin;
        set => this.RaiseAndSetIfChanged(ref _rememberLogin, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            this.RaiseAndSetIfChanged(ref _isBusy, value);
            this.RaisePropertyChanged(nameof(CanLogin));
        }
    }

    public bool CanLogin => !IsBusy
        && !string.IsNullOrWhiteSpace(Login)
        && !string.IsNullOrWhiteSpace(Password);

    

    private async Task LoginAsync(IAuthService auth)
    {
        ErrorText = null;
        IsBusy = true;

        try
        {
            var ok = await auth.LoginAsync(Login, Password);

            if (!ok)
            {
                ErrorText = "Неверный логин или пароль";
                return;
            }

            SaveRememberedLogin();
            _navigation.NavigateTo<MenuViewModel>();   // вход выполнен — в меню
        }
        catch (Exception ex)
        {
            ErrorText = "Ошибка подключения к базе данных";
            System.Diagnostics.Debug.WriteLine(ex);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void LoadRememberedLogin()
    {
        try
        {
            if (!File.Exists(RememberFilePath)) return;

            using var doc = JsonDocument.Parse(File.ReadAllText(RememberFilePath));
            if (doc.RootElement.TryGetProperty("login", out var login))
            {
                var saved = login.GetString();
                if (!string.IsNullOrWhiteSpace(saved))
                {
                    Login = saved;
                    RememberLogin = true;
                }
            }
        }
        catch { /* битый файл — просто игнорируем */ }
    }

    private void SaveRememberedLogin()
    {
        try
        {
            if (!RememberLogin)
            {
                if (File.Exists(RememberFilePath)) File.Delete(RememberFilePath);
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(RememberFilePath)!);
            File.WriteAllText(RememberFilePath,
                JsonSerializer.Serialize(new { login = Login }));
        }
        catch { /* не критично */ }
    }

}
