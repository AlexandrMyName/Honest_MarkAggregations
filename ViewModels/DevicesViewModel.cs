using IKAMark.Utils.Aggregations.Abstractions;
using IKAMark.Utils.Aggregations.Core;
using IKAMark.Utils.Aggregations.Services;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reactive;
using System.Threading.Tasks;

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
    public ReactiveCommand<DeviceRow?, Unit> ConnectCommand { get; }
    public ReactiveCommand<DeviceRow?, Unit> RemoveCommand { get; }

    public DevicesViewModel(IDeviceService devices, IDeviceEditor editor, ILogService log, INavigationService navigation)
        : base(navigation)
    {
        _devices = devices;
        _editor = editor;
        _log = log;

        AddCommand = ReactiveCommand.CreateFromTask(AddAsync);
        EditCommand = ReactiveCommand.CreateFromTask(EditAsync);
        DisconnectCommand = ReactiveCommand.Create(DisconnectAll);
        ConnectCommand = ReactiveCommand.CreateFromTask<DeviceRow?>(ConnectRowAsync);
        RemoveCommand = ReactiveCommand.Create<DeviceRow?>(RemoveRow);

        ReloadRows();

        // Сканер меняет статус через ActiveScannerConfigId
        _devices.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(IDeviceService.ActiveScannerConfigId))
                Refresh();
        };

        // Принтеры меняют статус через свой PropertyChanged
        _devices.Printers.PropertyChanged += (_, _) => Refresh();
    }

    private void ReloadRows()
    {
        Rows.Clear();
        foreach (var config in _devices.Devices) Rows.Add(new DeviceRow(config));
        Refresh();
    }

    private void Refresh()
    {
        foreach (var row in Rows)
            row.IsConnected = IsDeviceConnected(row.Config);
    }

    /// <summary>
    /// Статус подключения зависит от типа устройства:
    /// сканер — один активный (ActiveScannerConfigId),
    /// принтер — каждый подключается независимо (Printers.IsConnected).
    /// </summary>
    private bool IsDeviceConnected(DeviceConfig config)
    {
        return config.Kind switch
        {
            DeviceKind.Scanner => _devices.ActiveScannerConfigId == config.Id,
            DeviceKind.Printer => _devices.Printers.IsConnected(config.Id),
            _ => false
        };
    }

    private async Task AddAsync()
    {
        var result = await _editor.EditAsync(null);
        if (result is null) return;

        _devices.Add(result);
        ReloadRows();
        _log.Info($"Добавлено устройство: {result.Name}");
    }

    private async Task EditAsync()
    {
        if (SelectedRow is null) return;
        var edited = await _editor.EditAsync(SelectedRow.Config);
        if (edited is null) return;
        _devices.Update(edited);
        ReloadRows();
    }

    private void RemoveRow(DeviceRow? row)
    {
        if (row is null) return;
        _devices.Remove(row.Config.Id);
        ReloadRows();
    }

    private async Task ConnectRowAsync(DeviceRow? row)
    {
        if (row is null) return;
        var ok = await _devices.ConnectAsync(row.Config);
        if (ok) _log.Info($"Подключено: {row.Config.Name}");
        else _log.Warn($"Ошибка подключения: {row.Config.Name}");
        Refresh();
    }

    private void DisconnectAll()
    {
        // Отключает и сканер, и все принтеры — но НЕ трогает устройства других типов по одному
        _devices.DisconnectAll();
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

    public string ConnectionText => Config.Kind switch
    {
        DeviceKind.Printer => PrinterConnectionText(),
        DeviceKind.Scanner => ScannerConnectionText(),
        _ => "—"
    };

    private string PrinterConnectionText() => Config.PrinterType switch
    {
        PrinterConnectionType.TcpIp => $"TCP/IP {Config.IpAddress}:{Config.Port}",
        PrinterConnectionType.GodexDriver => $"Godex: {Config.PrinterName}",
        PrinterConnectionType.ZebraDriver => $"Zebra: {Config.PrinterName}",
        PrinterConnectionType.WindowsRaw => $"Windows RAW: {Config.PrinterName}",
        _ => "—"
    };

    private string ScannerConnectionText() => Config.ConnectionType switch
    {
        ScannerConnectionType.Snapi => "USB (SNAPI)",
        ScannerConnectionType.ComPort => $"COM ({Config.ComPortName})",
        ScannerConnectionType.TcpIp => $"TCP/IP {Config.IpAddress}:{Config.Port}",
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