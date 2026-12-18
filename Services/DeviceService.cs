//using IKAMark.Utils.Aggregations.Abstractions;
//using IKAMark.Utils.Aggregations.Core;
//using IKAMark.Utils.Aggregations.Models;
//using IKAMark.Utils.Devices.Communications;
//using System;
//using System.Collections.Generic;
//using System.Collections.ObjectModel;
//using System.ComponentModel;
//using System.IO;
//using System.Linq;
//using System.Text.Json;
//using System.Threading.Tasks;

//namespace IKAMark.Utils.Aggregations.Services;

//public interface IDeviceService : INotifyPropertyChanged
//{
//    Guid? ActiveScannerConfigId { get; }
//    ObservableCollection<DeviceConfig> Devices { get; }
//    IPrinterService Printers { get; }
//    IScannerCommunication? ActiveScanner { get; }

//    void Load();
//    void Add(DeviceConfig config);
//    void Update(DeviceConfig config);
//    void Remove(Guid id);
//    Task AutoConnectAsync();

//    Task<bool> ConnectAsync(DeviceConfig config);
//    void DisconnectScanner();
//    void DisconnectAll();

//    void SwitchScannerFunction(ScannerFunctionType function);

//    event Action<string, CodeType, ScannerFunctionType>? Scanned;
//    event Action<string, string>? DeviceLog;
//}

//public class DeviceService : IDeviceService
//{
//    private static readonly string ConfigPath = Path.Combine(
//        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
//        "IKAMark", "devices.json");

//    public ObservableCollection<DeviceConfig> Devices { get; } = new();
//    public IScannerCommunication? ActiveScanner { get; private set; }
//    public IPrinterService Printers { get; }

//    private Guid? _activeScannerConfigId;
//    public Guid? ActiveScannerConfigId => _activeScannerConfigId;

//    public event Action<string, CodeType, ScannerFunctionType>? Scanned;
//    public event Action<string, string>? DeviceLog;
//    public event PropertyChangedEventHandler? PropertyChanged;

//    private DeviceConfig? _activeScannerConfig;

//    public DeviceService(IPrinterService printerService)
//    {
//        Printers = printerService;
//    }

//    private void NotifyScannerChanged() =>
//        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ActiveScannerConfigId)));

//    public void Load()
//    {
//        Devices.Clear();
//        if (!File.Exists(ConfigPath)) return;
//        var list = JsonSerializer.Deserialize<List<DeviceConfig>>(File.ReadAllText(ConfigPath)) ?? new();
//        foreach (var d in list) Devices.Add(d);
//        Printers.Load();
//    }

//    public void Add(DeviceConfig config) { Devices.Add(config); Save(); }
//    public void Update(DeviceConfig config) => Save();

//    public void Remove(Guid id)
//    {
//        var device = Devices.FirstOrDefault(x => x.Id == id);
//        if (device is null) return;

//        if (device.Kind == DeviceKind.Scanner && _activeScannerConfig?.Id == id)
//            DisconnectScanner();
//        else if (device.Kind == DeviceKind.Printer)
//            Printers.Disconnect(id);

//        Devices.Remove(device);
//        Save();
//    }

//    public async Task AutoConnectAsync()
//    {
//        foreach (var d in Devices.Where(x => x.AutoConnect))
//            await ConnectAsync(d);
//    }

//    public async Task<bool> ConnectAsync(DeviceConfig config)
//    {
//        if (config.Kind == DeviceKind.Printer)
//            return await Printers.ConnectAsync(config);

//        if (config.Kind != DeviceKind.Scanner) return false;

//        DisconnectScanner();

//        var communication = CreateScannerCommunication(config);
//        if (communication is null) return false;

//        ActiveScanner = communication;
//        ActiveScanner.DataReceived += (code, type, func) =>
//        {
//            _activeScannerConfig = config;
//            Scanned?.Invoke(code, type, func);
//        };
//        ActiveScanner.Log += (level, text) => DeviceLog?.Invoke(level, text);

//        var ok = await ActiveScanner.ConnectAsync();
//        if (ok)
//        {
//            _activeScannerConfig = config;
//            _activeScannerConfigId = config.Id;
//        }
//        else
//        {
//            ActiveScanner.Dispose();
//            ActiveScanner = null;
//            _activeScannerConfig = null;
//            _activeScannerConfigId = null;
//        }

//        NotifyScannerChanged();
//        return ok;
//    }

//    public void DisconnectScanner()
//    {
//        ActiveScanner?.Disconnect();
//        ActiveScanner?.Dispose();
//        ActiveScanner = null;
//        _activeScannerConfig = null;
//        var changed = _activeScannerConfigId is not null;
//        _activeScannerConfigId = null;
//        if (changed) NotifyScannerChanged();
//    }

//    public void DisconnectAll()
//    {
//        DisconnectScanner();
//        Printers.DisconnectAll();
//    }

//    public void SwitchScannerFunction(ScannerFunctionType function) =>
//        ActiveScanner?.SwitchScannerFunction(function);

//    private static IScannerCommunication? CreateScannerCommunication(DeviceConfig config) =>
//        config.ConnectionType switch
//        {
//            ScannerConnectionType.Snapi => new ScannerSnapiCommunication(),
//            ScannerConnectionType.ComPort => new ScannerComCommunication(
//                config.ComPortName ?? "", config.BaudRate, config.DataMatrixLength, config.SsccLength),
//            _ => null
//        };

//    private void Save()
//    {
//        Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath)!);
//        File.WriteAllText(ConfigPath, JsonSerializer.Serialize(Devices.ToList(), new JsonSerializerOptions { WriteIndented = true }));
//    }
//}

 
using IKAMark.Utils.Aggregations.Abstractions; 
using IKAMark.Utils.Devices.Communications;
using IKAMark.Utils.Aggregations.Models;
using IKAMark.Utils.Aggregations.Core;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Linq;
using System;


namespace IKAMark.Utils.Aggregations.Services;

public interface IDeviceService : INotifyPropertyChanged
{

    Guid? ActiveScannerConfigId { get; }
    ObservableCollection<DeviceConfig> Devices { get; }
    IPrinterService Printers { get; }
    IScannerCommunication? ActiveScanner { get; }

    void Load();
    void Add(DeviceConfig config);
    void Update(DeviceConfig config);
    void Remove(Guid id);
    Task AutoConnectAsync();

    Task<bool> ConnectAsync(DeviceConfig config);
    void DisconnectScanner();
    void DisconnectAll();

    void SwitchScannerFunction(ScannerFunctionType function);

    event Action<string, CodeType, ScannerFunctionType>? Scanned;
    event Action<string, string>? DeviceLog;
}


public class DeviceService : IDeviceService
{

    private readonly IDeviceStore _store;

    public ObservableCollection<DeviceConfig> Devices => _store.Devices;
    public IScannerCommunication? ActiveScanner { get; private set; }
    public IPrinterService Printers { get; }

    private Guid? _activeScannerConfigId;
    public Guid? ActiveScannerConfigId => _activeScannerConfigId;

    public event Action<string, CodeType, ScannerFunctionType>? Scanned;
    public event Action<string, string>? DeviceLog;
    public event PropertyChangedEventHandler? PropertyChanged;

    private DeviceConfig? _activeScannerConfig;

    public DeviceService(IDeviceStore store, IPrinterService printerService)
    {
        _store = store;
        Printers = printerService;
    }

    private void NotifyScannerChanged() =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ActiveScannerConfigId)));


    public void Load() => _store.Load();
     
    public void Add(DeviceConfig config)    => _store.Upsert(config); 
    public void Update(DeviceConfig config) => _store.Upsert(config);


    public void Remove(Guid id)
    {
        var device = Devices.FirstOrDefault(x => x.Id == id);
        if (device is null) return;

        if (device.Kind == DeviceKind.Scanner && _activeScannerConfig?.Id == id) DisconnectScanner();
        else if (device.Kind == DeviceKind.Printer) Printers.Disconnect(id);
        _store.Remove(device);
    }


    public async Task AutoConnectAsync()
    {
        foreach (var d in Devices.Where(x => x.AutoConnect))
            await ConnectAsync(d);
    }


    public async Task<bool> ConnectAsync(DeviceConfig config)
    {

        if (config.Kind == DeviceKind.Printer)
            return await Printers.ConnectAsync(config);

        if (config.Kind != DeviceKind.Scanner) return false;

        DisconnectScanner();

        var communication = CreateScannerCommunication(config);
        if (communication is null) return false;

        ActiveScanner = communication;
        ActiveScanner.DataReceived += (code, type, func) =>
        {
            _activeScannerConfig = config;
            Scanned?.Invoke(code, type, func);
        };
        ActiveScanner.Log += (level, text) => DeviceLog?.Invoke(level, text);

        var ok = await ActiveScanner.ConnectAsync();
        if (ok){
            _activeScannerConfig = config;
            _activeScannerConfigId = config.Id;
        }
        else{
            ActiveScanner.Dispose();
            ActiveScanner = null;
            _activeScannerConfig = null;
            _activeScannerConfigId = null;
        }

        NotifyScannerChanged();
        return ok;
    }


    public void DisconnectScanner()
    {
        ActiveScanner?.Disconnect();
        ActiveScanner?.Dispose();
        ActiveScanner = null;
        _activeScannerConfig = null;
        var changed = _activeScannerConfigId is not null;
        _activeScannerConfigId = null;
        if (changed) NotifyScannerChanged();
    }


    public void DisconnectAll(){
        DisconnectScanner();
        Printers.DisconnectAll();
    }


    public void SwitchScannerFunction(ScannerFunctionType function) =>
        ActiveScanner?.SwitchScannerFunction(function);


    private static IScannerCommunication? CreateScannerCommunication(DeviceConfig config) =>
        config.ConnectionType switch
        {
            ScannerConnectionType.Snapi => new ScannerSnapiCommunication(), // ZEBRA (Режим SNAPI) 
            ScannerConnectionType.ComPort => new ScannerComCommunication(   // Любой сканер в режиме COM 
                config.ComPortName ?? "", config.BaudRate, config.DataMatrixLength, config.SsccLength),
            _ => null
        };
}

//________________________________________________________________
// Рефакторинг IKAMark
// 1. Рефакторинг HonestSign и внедрение HTTP ендпоинтов ( стабилизация версии) 
// ВАЖНО! Используется при наполнении агрегации, при загрузке файла с кодами (Import) : определение родителя и предложение расформировывания родительского кода .
// Запрещается! Агрегировать при наличии родительского кода у добавляемого 

//_________________________________________________________________
// 2. Вынос и рефакторинг функций камеры группового агрегирования 
// Эмулятор камеры добавить в этот проект . Для возможности тестирования 
// Архитектуру свести к CLEAN ARCHITECTURE со слоями Domain, Infrastructure (Реализация) , Application, Presentation (Desktop) 
 

// Дополнительные сервисы: 
// Использовать YARP (обратный прокси сервер)