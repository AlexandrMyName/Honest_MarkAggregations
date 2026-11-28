using IKAMark.Utils.Aggregations.Core;
using IKAMark.Utils.Aggregations.Models;
using System;
using System.IO;
using System.IO.Ports;
using System.Threading.Tasks;

namespace IKAMark.Utils.Devices.Communications;

/// <summary>
/// Подключение к сканеру через COM/RS232 (System.IO.Ports).
/// Сканер должен быть настроен на завершение посылки символом \r (CR).
/// </summary>
public class ScannerComCommunication : IScannerCommunication
{
    private readonly string _comName;
    private readonly int _baudRate;
    private readonly int? _dataMatrixLength;
    private readonly int? _ssccLength;

    private SerialPort? _port;
    private SerialDataReceivedEventHandler? _dataReceivedHandler;
    private ScannerFunctionType _funcType;
    private ScannerFunctionType _prevFuncType;
    private bool _disposed;

    public bool IsConnect { get; private set; }

    /// <summary>Сканер прислал данные: (код, тип кода, текущая функция). Поток — не UI.</summary>
    public event Action<string, CodeType, ScannerFunctionType>? DataReceived;

    /// <summary>Сообщения для журнала: (уровень info/warn/error, текст).</summary>
    public event Action<string, string>? Log;

    /// <summary>Таймаут ожидания конца посылки: без него ReadTo виснет навсегда при обрыве.</summary>
    private const int ReadTimeoutMs = 500;

    public ScannerComCommunication(
        string comName,
        int baudRate = 9600,
        int? dataMatrixLength = null,
        int? ssccLength = null,
        ScannerFunctionType initialFunction = ScannerFunctionType.None)
    {
        _comName = comName;
        _baudRate = baudRate;
        _dataMatrixLength = dataMatrixLength;
        _ssccLength = ssccLength;
        _funcType = initialFunction;
    }

    public Task<bool> ConnectAsync() => Task.Run(() =>
    {
        try
        {
            if (IsConnect) return true;
            if (_disposed) return false; // объект уже разобрали — пересоздавайте через фабрику

            if (string.IsNullOrWhiteSpace(_comName))
            {
                Log?.Invoke("error", "Ошибка подключения сканера: не задан COM-порт");
                return false;
            }

            var port = new SerialPort(_comName, _baudRate, Parity.None, 8, StopBits.One)
            {
                ReadTimeout = ReadTimeoutMs
            };

            try
            {
                port.Open();
            }
            catch (Exception ex)
            {
                port.Dispose();
                Log?.Invoke("error",
                    $"Не удалось открыть {_comName}: {ex.Message}. " +
                    "Проверьте USB и что порт не занят другой программой");
                return false;
            }

            _port = port;
            _dataReceivedHandler = OnPortDataReceived;
            port.DataReceived += _dataReceivedHandler;

            IsConnect = true;
            Log?.Invoke("info", $"Сканер подключен {_comName} ({_baudRate} бод)");
        }
        catch (Exception ex)
        {
            IsConnect = false;
            Log?.Invoke("error", $"Сканер не подключен [{ex.Message}]");
        }

        return IsConnect;
    });

    // Поток: тред пула SerialPort, НЕ UI
    private void OnPortDataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        // Локальная ссылка: порт мог закрыться, пока событие летело
        var port = _port;
        if (port is null || !port.IsOpen) return;

        string data;
        try
        {
            data = port.ReadTo("\r");
        }
        catch (Exception ex) when (
            ex is TimeoutException or          // посылка не закончилась за таймаут — ждём дальше
            InvalidOperationException or       // порт закрыли во время чтения (вкл. ObjectDisposedException)
            IOException)                       // USB выдернули
        {
            return;
        }

        try
        {
            if (string.IsNullOrEmpty(data)) return;

            // Служебный штрихкод — команда смены функции сканера
            var funcType = TryParseFunctionType(data);
            if (funcType != ScannerFunctionType.None)
            {
                RefreshedScannerFunction(funcType);
                DataReceived?.Invoke(data, CodeType.None, _funcType);
                return;
            }

            var codeType = DetermineCodeType(data);
            if (codeType == CodeType.None)
                Log?.Invoke("warn", $"Нераспознанный код: «{data}»");

            DataReceived?.Invoke(data, codeType, _funcType);
        }
        catch (Exception ex)
        {
            Log?.Invoke("error", $"Ошибка чтения из {_comName}: {ex.Message}");
        }
    }

    private CodeType DetermineCodeType(string data)
    {
        if (_dataMatrixLength is > 0 && data.Length == _dataMatrixLength)
            return CodeType.DataMatrix;
        if (_ssccLength is > 0 && data.Length == _ssccLength)
            return CodeType.SSCC;

        // Эвристика: DataMatrix ЧЗ начинается с "01", SSCC — с "00"
        if (data.Length > 28 && data[0] == '0' && data[1] == '1')
            return CodeType.DataMatrix;
        if (data[0] == '0')
            return CodeType.SSCC;

        return CodeType.None;
    }

    private static ScannerFunctionType TryParseFunctionType(string? dataLabel) =>
        dataLabel is not null &&
        Enum.TryParse(dataLabel, ignoreCase: true, out ScannerFunctionType func)
            ? func
            : ScannerFunctionType.None;

    public void RefreshedScannerFunction(ScannerFunctionType functionType)
    {
        _prevFuncType = _funcType;
        _funcType = functionType;
        Log?.Invoke("info", $"Функция сканера изменена на «{functionType}»");
    }

    public ScannerFunctionType ReturnPrevFunctionType() => _funcType = _prevFuncType;

    public void SwitchScannerFunction(ScannerFunctionType funcType) => _funcType = funcType;

    // У COM-сканера нет управляемых LED/бипера — управление остаётся в его конфигурации
    public void SetLight(ScannerColorType color, bool isActive) { }
    public void PickScannerWelcome() { }
    public void PickScannerError() { }

    public void Disconnect()
    {
        var port = _port;
        _port = null;

        if (port is not null)
        {
            if (_dataReceivedHandler is not null)
                port.DataReceived -= _dataReceivedHandler;
            _dataReceivedHandler = null;

            try
            {
                if (port.IsOpen) port.Close();
                port.Dispose();
            }
            catch (Exception ex)
            {
                Log?.Invoke("warn", $"Ошибка закрытия {_comName}: {ex.Message}");
            }
        }

        IsConnect = false;
        Log?.Invoke("info", $"Сканер {_comName} отключен");
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Disconnect();
    }
}
