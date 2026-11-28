using IKAMark.Utils.Aggregations.Core;
using IKAMark.Utils.Aggregations.Models;
using IKAMark.Utils.Devices.Communications;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;


namespace IKAMark.Utils.Aggregations.Services;


public interface IDeviceService : INotifyPropertyChanged
{
    /// <summary>Id устройства, подключённого сейчас (null — ничего не подключено).</summary>
    Guid? ActiveConfigId { get; }

    ObservableCollection<DeviceConfig> Devices { get; }

    void Load();
    void Add(DeviceConfig config);
    void Update(DeviceConfig config);
    void Remove(Guid id);

    /// <summary>
    /// Подключает при старте первое сканирующее устройство с флагом AutoConnect.
    /// Вызывать после Load() из UI-потока.
    /// </summary>
    Task AutoConnectAsync();

    IScannerCommunication? ActiveScanner { get; }
    Task<bool> ConnectAsync(DeviceConfig config);
    void Disconnect();
    void SwitchScannerFunction(ScannerFunctionType function);

    /// <summary>
    /// Событие от активного сканера — на него подписывается окно агрегации.
    /// </summary>
    event Action<string, CodeType, ScannerFunctionType>? Scanned;

    /// <summary>Сообщения от подключений для журнала: (уровень info/warn/error, текст).</summary>
    event Action<string, string>? DeviceLog;
}


public class DeviceService : IDeviceService, INotifyPropertyChanged
{
    private static readonly string ConfigPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "IKAMark", "devices.json");

    public ObservableCollection<DeviceConfig> Devices { get; } = new();

    public IScannerCommunication? ActiveScanner { get; private set; }

    private Guid? _activeConfigId;
    public Guid? ActiveConfigId => _activeConfigId;

    public event Action<string, CodeType, ScannerFunctionType>? Scanned;
    public event Action<string, string>? DeviceLog;
    public event PropertyChangedEventHandler? PropertyChanged;

    private DeviceConfig? _activeConfig;

    /// <summary>Нотификация для UI: список устройств обновляет индикаторы подключения.</summary>
    private void NotifyActiveChanged()
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ActiveConfigId)));
    }

    public void Load()
    {
        Devices.Clear();
        if (!File.Exists(ConfigPath)) return;

        var list = JsonSerializer.Deserialize<List<DeviceConfig>>(
            File.ReadAllText(ConfigPath)) ?? new List<DeviceConfig>();
        foreach (var d in list) Devices.Add(d);
    }

    public void Add(DeviceConfig config)
    {
        Devices.Add(config);
        Save();
    }

    /// <summary>
    /// Подключает при старте первое сканирующее устройство с флагом AutoConnect.
    /// Вызывать после Load(), в UI-потоке — продолжения await вернутся в UI.
    /// </summary>
    public async Task AutoConnectAsync()
    {
        var candidate = Devices.FirstOrDefault(d =>
            d.Kind == DeviceKind.Scanner && d.AutoConnect);

        if (candidate is null)
        {
            DeviceLog?.Invoke("info", "Автоподключение: нет устройств с флагом «подключать автоматически»");
            return;
        }

        DeviceLog?.Invoke("info", $"Автоподключение: {candidate.Name}");
        await ConnectAsync(candidate);
    }


    public void Update(DeviceConfig config) => Save(); // конфиг — тот же экземпляр из Devices

    public void Remove(Guid id)
    {
        var device = Devices.FirstOrDefault(x => x.Id == id);
        if (device is null) return;

        if (_activeConfig?.Id == id) Disconnect();

        Devices.Remove(device);
        Save();
    }

    public async Task<bool> ConnectAsync(DeviceConfig config)
    {
        Disconnect();

        // Принтеры и камеры пока не поддерживаются: конфиг сохранён, подключения нет
        if (config.Kind != DeviceKind.Scanner)
        {
            DeviceLog?.Invoke("warn",
                $"{config.Name}: тип «{config.Kind}» пока не поддерживается — " +
                "устройство сохранено, подключение появится позже");
            return false;
        }

        var communication = CreateCommunication(config);
        if (communication is null)
        {
            DeviceLog?.Invoke("error", $"Не удалось создать подключение для «{config.Name}»");
            return false;
        }

        ActiveScanner = communication;

        ActiveScanner.DataReceived += (code, type, func) =>
        {
            _activeConfig = config;
            Scanned?.Invoke(code, type, func);
        };
        ActiveScanner.Log += (level, text) => DeviceLog?.Invoke(level, text);

        var ok = await ActiveScanner.ConnectAsync();

        if (ok)
        {
            _activeConfig = config;
            _activeConfigId = config.Id;
        }
        else
        {
            // Подключение не удалось — гасим всё, чтобы не оставлять полуживого сканера
            ActiveScanner.Dispose();
            ActiveScanner = null;
            _activeConfig = null;
            _activeConfigId = null;
        }

        NotifyActiveChanged();
        return ok;
    }

    public void Disconnect()
    {
        ActiveScanner?.Disconnect();
        ActiveScanner?.Dispose();
        ActiveScanner = null;
        _activeConfig = null;

        var changed = _activeConfigId is not null;
        _activeConfigId = null;

        if (changed) NotifyActiveChanged();
    }

    public void SwitchScannerFunction(ScannerFunctionType function) =>
        ActiveScanner?.SwitchScannerFunction(function);

    private static IScannerCommunication? CreateCommunication(DeviceConfig config) =>
        config.Kind switch
        {
            DeviceKind.Scanner => config.ConnectionType switch
            {
                ScannerConnectionType.Snapi => new ScannerSnapiCommunication(),
                ScannerConnectionType.ComPort => new ScannerComCommunication(
                    config.ComPortName ?? "",
                    config.BaudRate,
                    config.DataMatrixLength,
                    config.SsccLength),
                _ => null
            },
            // Принтеры и камеры — заглушки: сохраняем конфиг, подключение пока недоступно
            DeviceKind.Printer => null,
            DeviceKind.Camera => null,
            _ => null
        };

    private void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath)!);
        File.WriteAllText(ConfigPath, JsonSerializer.Serialize(
            Devices.ToList(),
            new JsonSerializerOptions { WriteIndented = true }));
    }
}
