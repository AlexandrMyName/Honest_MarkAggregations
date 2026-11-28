using IKAMark.Utils.Aggregations.Services;
using ReactiveUI;
using System;
using System.Reactive;

namespace IKAMark.Utils.Aggregations.ViewModels;

public class SettingsViewModel : ViewModelBase
{
    private readonly IConnectionSettingsProvider _connections;
    private readonly INavigationService _navigation;

    private string _honestSignHost;
    private string _honestSignPortText;
    private bool _honestSignUseHttps;
    private string _databaseHost;
    private string _databasePortText;
    private string _databaseName;

    public string HonestSignHost
    {
        get => _honestSignHost;
        set { this.RaiseAndSetIfChanged(ref _honestSignHost, value); Apply(); }
    }

    public string HonestSignPortText
    {
        get => _honestSignPortText;
        set { this.RaiseAndSetIfChanged(ref _honestSignPortText, value); Apply(); }
    }

    public bool HonestSignUseHttps
    {
        get => _honestSignUseHttps;
        set { this.RaiseAndSetIfChanged(ref _honestSignUseHttps, value); Apply(); }
    }

    public string DatabaseHost
    {
        get => _databaseHost;
        set { this.RaiseAndSetIfChanged(ref _databaseHost, value); Apply(); }
    }

    public string DatabasePortText
    {
        get => _databasePortText;
        set { this.RaiseAndSetIfChanged(ref _databasePortText, value); Apply(); }
    }

    public string DatabaseName
    {
        get => _databaseName;
        set { this.RaiseAndSetIfChanged(ref _databaseName, value); Apply(); }
    }

    public string StatusText
    {
        get => _statusText;
        set => this.RaiseAndSetIfChanged(ref _statusText, value);
    }
    private string _statusText = string.Empty;
     

    public SettingsViewModel(
        IConnectionSettingsProvider connections,
        INavigationService navigation) : base(navigation)
    {
        _connections = connections;
        _navigation = navigation;

        // Стартовые значения — из файла. Они заведомо корректны,
        // потому что в файл попадают только проверенные данные
        var c = _connections.Current;
        _honestSignHost = c.HonestSignHost;
        _honestSignPortText = c.HonestSignPort.ToString();
        _honestSignUseHttps = c.HonestSignUseHttps;
        _databaseHost = c.DatabaseHost;
        _databasePortText = c.DatabasePort.ToString();
        _databaseName = c.DatabaseName;
         
    }

    private void Apply()
    {
        var error = Validate(out var honestPort, out var dbPort);
        if (error is not null)
        {
            // Текущая конфигурация остаётся последней корректной —
            // другие экраны продолжают работать с ней же
            StatusText = error;
            return;
        }

        var c = _connections.Current;
        c.HonestSignHost = _honestSignHost.Trim();
        c.HonestSignPort = honestPort;
        c.HonestSignUseHttps = _honestSignUseHttps;
        c.DatabaseHost = _databaseHost.Trim();
        c.DatabasePort = dbPort;
        c.DatabaseName = _databaseName.Trim();

        try
        {
            _connections.Save();
            StatusText = string.Empty;
        }
        catch (Exception ex)
        {
            StatusText = $"Не удалось сохранить настройки: {ex.Message}";
        }
    }

    private string? Validate(out int honestPort, out int dbPort)
    {
        honestPort = 0;
        dbPort = 0;

        if (string.IsNullOrWhiteSpace(_honestSignHost))
            return "Укажите адрес HonestSignService";

        if (string.IsNullOrWhiteSpace(_databaseHost))
            return "Укажите адрес сервера базы данных";

        if (string.IsNullOrWhiteSpace(_databaseName))
            return "Укажите имя базы данных";

        if (!int.TryParse(_honestSignPortText?.Trim(), out honestPort) ||
            honestPort is < 1 or > 65535)
            return "Порт HonestSignService — число от 1 до 65535";

        if (!int.TryParse(_databasePortText?.Trim(), out dbPort) ||
            dbPort is < 1 or > 65535)
            return "Порт базы данных — число от 1 до 65535";

        return null;
    }
  
}
