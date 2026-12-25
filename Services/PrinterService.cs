using IKAMark.Utils.Aggregations.Abstractions;
using IKAMark.Utils.Aggregations.Core;
using IKAMark.Utils.Aggregations.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Linq;
using System.IO;
using System;


namespace IKAMark.Utils.Aggregations.Services;


public interface IPrinterCommunication : IDisposable
{

    bool IsConnected { get; }
    string PrinterName { get; }
    event Action<string, bool>? Log;

    Task<bool> ConnectAsync();
    void Disconnect();
    Task SendRawAsync(string rawData);
}


public class PrinterService : IPrinterService
{
    private static readonly string DefaultPrinterPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "IKAMark", "default-printer.txt");

    private readonly ILabelTemplateService _labels;
    private readonly IDeviceStore _devices;

    private readonly Dictionary<Guid, IPrinterCommunication> _connected = new();
    private Guid? _defaultPrinterId;

    public Guid? DefaultPrinterId
    {
        get => _defaultPrinterId;
        set
        {
            _defaultPrinterId = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DefaultPrinterId)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public PrinterService(ILabelTemplateService labels, IDeviceStore devices)
    {
        _labels = labels;
        _devices = devices;

        // Выбранный по умолчанию принтер переживает перезапуск
        if (File.Exists(DefaultPrinterPath) && Guid.TryParse(File.ReadAllText(DefaultPrinterPath), out var saved))
            DefaultPrinterId = saved;
    }

    public bool IsConnected(Guid printerId) => _connected.ContainsKey(printerId);

    // Подключение  
    public async Task<bool> ConnectAsync(DeviceConfig config)
    {
        if (config.Kind != DeviceKind.Printer) return false;

        if (_connected.TryGetValue(config.Id, out var old))
        {
            old.Disconnect();
            old.Dispose();
            _connected.Remove(config.Id);
        }

        var comm = CreateCommunication(config);
        comm.Log += (msg, ok) => { };

        var ok = await comm.ConnectAsync();
        if (ok)
        {
            _connected[config.Id] = comm;
            if (DefaultPrinterId == null)
            {
                DefaultPrinterId = config.Id;
                PersistDefaultPrinter();
            }
        }
        else
        {
            comm.Dispose();
        }

        NotifyConnectionsChanged();
        return ok;
    }

    public void Disconnect(Guid printerId)
    {
        if (_connected.TryGetValue(printerId, out var comm))
        {
            comm.Disconnect();
            comm.Dispose();
            _connected.Remove(printerId);
            NotifyConnectionsChanged();
        }
    }

    public void DisconnectAll()
    {
        foreach (var comm in _connected.Values)
        {
            comm.Disconnect();
            comm.Dispose();
        }
        _connected.Clear();
        NotifyConnectionsChanged();
    }

    private void NotifyConnectionsChanged() =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));

    private void PersistDefaultPrinter()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DefaultPrinterPath)!);
            if (DefaultPrinterId is Guid def) File.WriteAllText(DefaultPrinterPath, def.ToString());
        }
        catch { /* сохранение дефолта не должно ронять печать */ }
    }

    // ─── Печать ─────────────────────────────────────────────────────

    public async Task SendToAsync(Guid printerId, string rawData)
    {
        if (!_connected.TryGetValue(printerId, out var comm))
            throw new Exception($"Принтер {printerId} не подключен");
        await comm.SendRawAsync(rawData);
    }

    public async Task PrintLabelAsync(string code, string firstLine = "", string secondLine = "", Guid? templateId = null)
    {
        // страховка: шаблоны могли не успеть загрузиться к моменту печати
        await _labels.LoadAsync();

        var tid = templateId ?? DefaultPrinterId;
        if (tid == null) throw new Exception("Не выбран принтер по умолчанию");

        var config = _devices.Devices.FirstOrDefault(d => d.Id == tid.Value && d.Kind == DeviceKind.Printer);
        if (config is null)
            throw new Exception("Принтер по умолчанию не найден в устройствах — выберите его в «Устройствах»");

        // подключаем, если ещё не подключен — печать сама тянет соединение
        if (!_connected.ContainsKey(tid.Value))
        {
            var ok = await ConnectAsync(config);
            if (!ok) throw new Exception($"Принтер «{config.Name}» не подключился");
        }

        if (string.IsNullOrEmpty(config.PrinterTemplate))
            throw new Exception("Шаблон не назначен принтеру — назначьте его в редакторе этикеток");

        // назначение хранится как Id шаблона; для старых назначений — сравнение по содержимому
        var template = _labels.Templates.FirstOrDefault(t => t.Id.ToString() == config.PrinterTemplate)
                       ?? _labels.Templates.FirstOrDefault(t => t.Content == config.PrinterTemplate);

        if (template is null)
            throw new Exception("Назначенный шаблон был отредактирован или удалён — назначьте заново");

        var rawData = template.Apply(code, firstLine, secondLine);
        await SendToAsync(tid.Value, rawData);
    }

    public List<string> GetAvailablePrinterNames()
    {
        try { return RawPrinterHelper.GetLocalPrinters(); }
        catch { return new List<string>(); }
    }

    private static IPrinterCommunication CreateCommunication(DeviceConfig config)
    {
        return config.PrinterType switch
        {
            PrinterConnectionType.TcpIp =>
                new TcpPrinterCommunication(config.IpAddress ?? "", config.Port),

            PrinterConnectionType.GodexDriver =>
                new GodexDriverCommunication(config.PrinterName ?? ""),

            PrinterConnectionType.ZebraDriver =>
                new ZebraDriverCommunication(config.PrinterName ?? ""),

            PrinterConnectionType.WindowsRaw =>
                new WindowsRawPrinterCommunication(config.PrinterName ?? ""),

            _ => throw new ArgumentException($"Неизвестный тип принтера: {config.PrinterType}")
        };
    }
}

// ─── TCP ────────────────────────────────────────────────────────────────────
public class TcpPrinterCommunication : IPrinterCommunication
{
    private System.Net.Sockets.TcpClient? _client;
    private readonly string _ip;
    private readonly int _port;

    public bool IsConnected => _client?.Connected ?? false;
    public string PrinterName => $"TCP {_ip}:{_port}";
    public event Action<string, bool>? Log;

    public TcpPrinterCommunication(string ip, int port)
    {
        _ip = ip; _port = port;
    }

    public Task<bool> ConnectAsync()
    {
        try
        {
            _client = new System.Net.Sockets.TcpClient();
            _client.ConnectAsync(_ip, _port).Wait(5000);
            var ok = _client.Connected;
            Log?.Invoke($"TCP подключен к {_ip}:{_port}", ok);
            return Task.FromResult(ok);
        }
        catch (Exception ex)
        {
            _client = null;
            Log?.Invoke($"TCP ошибка: {ex.Message}", false);
            return Task.FromResult(false);
        }
    }

    public void Disconnect() { _client?.Close(); _client = null; }

    public async Task SendRawAsync(string rawData)
    {
        if (_client == null || !_client.Connected) throw new Exception("TCP принтер не подключен");
        var bytes = System.Text.Encoding.ASCII.GetBytes(rawData);
        await _client.GetStream().WriteAsync(bytes, 0, bytes.Length);
        Log?.Invoke($"TCP отправлено {bytes.Length} байт", true);
    }

    public void Dispose() => Disconnect();
}

// Godex (COM-драйвер)  
public class GodexDriverCommunication : IPrinterCommunication
{
    private dynamic? _func;
    private readonly string _printerName;
    public bool IsConnected { get; private set; }
    public string PrinterName => _printerName;
    public event Action<string, bool>? Log;

    public GodexDriverCommunication(string printerName) { _printerName = printerName; }

    public Task<bool> ConnectAsync()
    {
        try
        {
            var type = Type.GetTypeFromProgID("GoDEXATL.Function");
            if (type == null)
            {
                Log?.Invoke("GoDEXATL.Function не зарегистрирован", false);
                return Task.FromResult(false);
            }
            _func = Activator.CreateInstance(type);
            IsConnected = _func != null;
            Log?.Invoke($"Godex '{_printerName}': драйвер доступен", IsConnected);
            return Task.FromResult(IsConnected);
        }
        catch (Exception ex)
        {
            Log?.Invoke($"Godex ошибка: {ex.Message}", false);
            return Task.FromResult(false);
        }
    }

    public async Task SendRawAsync(string rawData)
    {
        if (_func == null) throw new Exception("Godex не подключен");
        try
        {
            // Каждое задание: открыть порт → отправить → закрыть.
            // Иначе драйвер буферизует команды, и печать выезжает только при выходе из приложения.
            var open = (string)_func.OpenDriver(_printerName);
            if (open != "1") throw new Exception($"Не удалось открыть порт Godex '{_printerName}'");

            _func.sendcommand(rawData);
            Log?.Invoke("Godex: задание отправлено", true);
        }
        catch (Exception ex)
        {
            Log?.Invoke($"Godex ошибка: {ex.Message}", false);
            throw;
        }
        finally
        {
            try { _func?.closeport(); } catch { }
        }
    }

    public void Disconnect()
    {
        try { _func?.closeport(); } catch { }
        _func = null; IsConnected = false;
    }

    public void Dispose() => Disconnect();
}


// ─── Zebra (SDK или заглушка) ───────────────────────────────────────────────
public class ZebraDriverCommunication : IPrinterCommunication
{
    private readonly string _printerName;
#if ZEBRA_SDK
    private DriverPrinterConnection? _connection;
    public bool IsConnected => _connection?.Connected ?? false;
#else
    private bool _isConnected;
    public bool IsConnected => _isConnected;
#endif
    public string PrinterName => _printerName;
    public event Action<string, bool>? Log;

    public ZebraDriverCommunication(string printerName) { _printerName = printerName; }

    public Task<bool> ConnectAsync()
    {
        try
        {
#if ZEBRA_SDK
            _connection = new DriverPrinterConnection(_printerName);
            _connection.Open();
            var ok = _connection.Connected;
#else
            // Заглушка: считаем подключенным, если принтер есть в системе
            _isConnected = RawPrinterHelper.PrinterExists(_printerName);
            var ok = _isConnected;
#endif
            Log?.Invoke($"Zebra '{_printerName}': {(ok ? "OK" : "ошибка")}", ok);
            return Task.FromResult(ok);
        }
        catch (Exception ex)
        {
            Log?.Invoke($"Zebra ошибка: {ex.Message}", false);
            return Task.FromResult(false);
        }
    }

    public void Disconnect()
    {
#if ZEBRA_SDK
        try { _connection?.Close(); } catch { }
        _connection = null;
#else
        _isConnected = false;
#endif
    }

    public Task SendRawAsync(string rawData)
    {
        if (!IsConnected) throw new Exception("Zebra не подключена");
        try
        {
#if ZEBRA_SDK
            var bytes = System.Text.Encoding.ASCII.GetBytes(rawData);
            _connection!.Write(bytes, 0, bytes.Length);
#else
            var bytes = System.Text.Encoding.ASCII.GetBytes(rawData);
            var ok = RawPrinterHelper.Send(_printerName, bytes);
            if (!ok) throw new Exception($"Не удалось отправить на {_printerName}");
#endif
            Log?.Invoke($"Zebra отправлено", true);
            return Task.CompletedTask;
        }
        catch (Exception ex) { Log?.Invoke($"Zebra ошибка: {ex.Message}", false); throw; }
    }

    public void Dispose() => Disconnect();
}

// ─── Windows RAW (TCS, USB) ─────────────────────────────────────────────────
public class WindowsRawPrinterCommunication : IPrinterCommunication
{
    private readonly string _printerName;
    public bool IsConnected { get; private set; }
    public string PrinterName => _printerName;
    public event Action<string, bool>? Log;

    public WindowsRawPrinterCommunication(string printerName) { _printerName = printerName; }

    public Task<bool> ConnectAsync()
    {
        IsConnected = RawPrinterHelper.PrinterExists(_printerName);
        Log?.Invoke($"Windows RAW '{_printerName}': {(IsConnected ? "найден" : "не найден")}", IsConnected);
        return Task.FromResult(IsConnected);
    }

    public void Disconnect() { IsConnected = false; }

    public Task SendRawAsync(string rawData)
    {
        if (!IsConnected) throw new Exception($"Принтер '{_printerName}' недоступен");
        var bytes = System.Text.Encoding.ASCII.GetBytes(rawData);
        var ok = RawPrinterHelper.Send(_printerName, bytes);
        if (!ok) throw new Exception($"Не удалось отправить на {_printerName}");
        Log?.Invoke($"Windows RAW отправлено", true);
        return Task.CompletedTask;
    }

    public void Dispose() => Disconnect();
}

// ─── P/Invoke ───────────────────────────────────────────────────────────────
public static class RawPrinterHelper
{
    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential, CharSet = System.Runtime.InteropServices.CharSet.Ansi)]
    private struct DOCINFOA
    {
        [System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.LPStr)] public string pDocName;
        [System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.LPStr)] public string pOutputFile;
        [System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.LPStr)] public string pDataType;
    }

    [System.Runtime.InteropServices.DllImport("winspool.Drv", EntryPoint = "OpenPrinterA", SetLastError = true, CharSet = System.Runtime.InteropServices.CharSet.Ansi)]
    private static extern bool OpenPrinter(string szPrinter, out IntPtr hPrinter, IntPtr pd);

    [System.Runtime.InteropServices.DllImport("winspool.Drv", SetLastError = true)]
    private static extern bool ClosePrinter(IntPtr hPrinter);

    [System.Runtime.InteropServices.DllImport("winspool.Drv", EntryPoint = "StartDocPrinterA", SetLastError = true, CharSet = System.Runtime.InteropServices.CharSet.Ansi)]
    private static extern bool StartDocPrinter(IntPtr hPrinter, int level, [System.Runtime.InteropServices.In] ref DOCINFOA di);

    [System.Runtime.InteropServices.DllImport("winspool.Drv", SetLastError = true)]
    private static extern bool EndDocPrinter(IntPtr hPrinter);
    [System.Runtime.InteropServices.DllImport("winspool.Drv", SetLastError = true)]
    private static extern bool StartPagePrinter(IntPtr hPrinter);
    [System.Runtime.InteropServices.DllImport("winspool.Drv", SetLastError = true)]
    private static extern bool EndPagePrinter(IntPtr hPrinter);

    [System.Runtime.InteropServices.DllImport("winspool.Drv", EntryPoint = "WritePrinter", SetLastError = true)]
    private static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, int dwCount, out int dwWritten);

    [System.Runtime.InteropServices.DllImport("winspool.Drv", EntryPoint = "EnumPrintersA", SetLastError = true, CharSet = System.Runtime.InteropServices.CharSet.Ansi)]
    private static extern bool EnumPrinters(uint flags, string name, uint level, IntPtr buffer, int cbBuffer, out int pcbNeeded, out int pcReturned);

    [Flags]
    private enum PrinterEnumFlags : uint { Local = 0x00000002, Connections = 0x00000004 }

    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential, CharSet = System.Runtime.InteropServices.CharSet.Ansi)]
    private struct PRINTER_INFO_4
    {
        [System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.LPStr)] public string pPrinterName;
        public string pServerName;
        public uint Attributes;
    }

    public static List<string> GetLocalPrinters()
    {
        var result = new List<string>();
        EnumPrinters((uint)(PrinterEnumFlags.Local | PrinterEnumFlags.Connections), null, 4, IntPtr.Zero, 0, out int needed, out _);
        if (needed <= 0) return result;

        IntPtr buffer = System.Runtime.InteropServices.Marshal.AllocHGlobal(needed);
        try
        {
            if (EnumPrinters((uint)(PrinterEnumFlags.Local | PrinterEnumFlags.Connections), null, 4, buffer, needed, out _, out int returned))
            {
                int structSize = System.Runtime.InteropServices.Marshal.SizeOf(typeof(PRINTER_INFO_4));
                for (int i = 0; i < returned; i++)
                {
                    var info = System.Runtime.InteropServices.Marshal.PtrToStructure<PRINTER_INFO_4>(IntPtr.Add(buffer, i * structSize));
                    if (!string.IsNullOrEmpty(info.pPrinterName))
                        result.Add(info.pPrinterName);
                }
            }
        }
        finally { System.Runtime.InteropServices.Marshal.FreeHGlobal(buffer); }
        return result;
    }

    public static bool PrinterExists(string name) => GetLocalPrinters().Contains(name);

    public static bool Send(string printerName, byte[] data)
    {
        if (string.IsNullOrWhiteSpace(printerName) || data == null || data.Length == 0) return false;
        if (!OpenPrinter(printerName, out IntPtr hPrinter, IntPtr.Zero)) return false;

        try
        {
            var di = new DOCINFOA { pDocName = "IKAMark Job", pDataType = "RAW" };
            if (!StartDocPrinter(hPrinter, 1, ref di)) return false;
            try
            {
                if (!StartPagePrinter(hPrinter)) return false;
                try
                {
                    IntPtr pnt = System.Runtime.InteropServices.Marshal.AllocHGlobal(data.Length);
                    try
                    {
                        System.Runtime.InteropServices.Marshal.Copy(data, 0, pnt, data.Length);
                        return WritePrinter(hPrinter, pnt, data.Length, out int written) && written == data.Length;
                    }
                    finally { System.Runtime.InteropServices.Marshal.FreeHGlobal(pnt); }
                }
                finally { EndPagePrinter(hPrinter); }
            }
            finally { EndDocPrinter(hPrinter); }
        }
        finally { ClosePrinter(hPrinter); }
    }
}
