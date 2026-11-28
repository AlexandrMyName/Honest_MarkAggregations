
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reactive;
using System.Threading.Tasks;
using System.Windows.Input;
using IKAMark.Utils.Aggregations.Core;
using IKAMark.Utils.Aggregations.Services;
using ReactiveUI;

namespace IKAMark.Utils.Aggregations.ViewModels;

public class DevicesViewModel : ViewModelBase
{
    private readonly IDeviceService _devices;
    private readonly IDeviceEditor _editor;
    private readonly ILogService _log;

    public ObservableCollection<DeviceRow> Rows { get; } = new();

    private DeviceRow? _selectedRow;
    public DeviceRow? SelectedRow
    {
        get => _selectedRow;
        set => this.RaiseAndSetIfChanged(ref _selectedRow, value);
    }

    public ReactiveCommand<Unit, Unit> AddCommand { get; }
    public ReactiveCommand<Unit, Unit> EditCommand { get; }
    public ReactiveCommand<Unit, Unit> DisconnectCommand { get; }

    // Команды строк принимают строку параметром — выделение для них не нужно
    public ReactiveCommand<DeviceRow?, Unit> ConnectCommand { get; }
    public ReactiveCommand<DeviceRow?, Unit> RemoveCommand { get; }

    public DevicesViewModel(
        IDeviceService devices,
        IDeviceEditor editor,
        ILogService log,
        INavigationService navigation) : base(navigation)
    {
        _devices = devices;
        _editor = editor;
        _log = log;

        AddCommand = ReactiveCommand.Create(Add);
        EditCommand = ReactiveCommand.CreateFromTask(EditAsync);
        DisconnectCommand = ReactiveCommand.Create(DisconnectAll);

        ConnectCommand = ReactiveCommand.CreateFromTask<DeviceRow?>(ConnectRowAsync);
        RemoveCommand = ReactiveCommand.Create<DeviceRow?>(RemoveRow);

        ReloadRows();

        // Реакция на события сервиса: подключение/отключение обновляет индикаторы
        _devices.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(IDeviceService.ActiveConfigId))
                Refresh();
        };
    }

    private void ReloadRows()
    {
        Rows.Clear();
        foreach (var config in _devices.Devices)
            Rows.Add(new DeviceRow(config));
        Refresh();
    }

    private void Refresh()
    {
        foreach (var row in Rows)
            row.IsConnected = _devices.ActiveConfigId == row.Config.Id;
    }

    private void Add()
    {
        var editTask = _editor.EditAsync(null);
        editTask.ContinueWith(t =>
        {
            if (t.Status != TaskStatus.RanToCompletion || t.Result is null) return;

            _devices.Add(t.Result);
            ReloadRows();    
            _log.Info($"Добавлено устройство: {t.Result.Name} ({t.Result.ConnectionType})");
        }, TaskScheduler.FromCurrentSynchronizationContext());
    }


    private async Task EditAsync()
    {
        if (SelectedRow is null) return;

        var edited = await _editor.EditAsync(SelectedRow.Config);
        if (edited is null) return;

        _devices.Update(edited);
        _log.Info($"Изменено устройство: {edited.Name}");
        ReloadRows();
    }

    private void RemoveRow(DeviceRow? row)
    {
        if (row is null) return;

        _devices.Remove(row.Config.Id);
        _log.Info($"Устройство удалено: {row.Config.Name}");
        ReloadRows();
    }

    private async Task ConnectRowAsync(DeviceRow? row)
    {
        if (row is null) return;

        var ok = await _devices.ConnectAsync(row.Config);
        if (ok)
            _log.Info($"Сканер подключен: {row.Config.Name}");
        else
            _log.Warn($"Сканер не подключился: {row.Config.Name} — смотрите журнал");

        Refresh();
    }

    private void DisconnectAll()
    {
        _devices.Disconnect();
        Refresh();
    }
}


public class DeviceRow : INotifyPropertyChanged
{
    public DeviceConfig Config { get; }

    public string Name => Config.Name;
    public string KindText => Config.Kind switch
    {
        DeviceKind.Scanner => "Сканер",
        DeviceKind.Printer => "Принтер",
        DeviceKind.Camera => "Камера",
        _ => "—"
    };
    public string ConnectionText => Config.ConnectionType switch
    {
        ScannerConnectionType.Snapi => "USB (SNAPI)",
        ScannerConnectionType.ComPort => $"COM ({Config.ComPortName})",
        _ => "—"
    };

    private bool _isConnected;
    public bool IsConnected
    {
        get => _isConnected;
        set
        {
            if (_isConnected == value) return;
            _isConnected = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsConnected)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public DeviceRow(DeviceConfig config) => Config = config;
}