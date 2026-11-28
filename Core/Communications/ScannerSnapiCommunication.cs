using CoreScanner;
using IKAMark.Utils.Aggregations.Core;
using IKAMark.Utils.Aggregations.Models;
using System;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace IKAMark.Utils.Devices.Communications;

/// <summary>
/// Подключение к Zebra-сканеру по USB через SNAPI (драйвер Zebra CoreScanner).
/// Требует установленный Zebra CoreScanner Driver и сканер в режиме SNAPI
/// (в режиме HID-KBW события через SDK не приходят).
/// </summary>
public class ScannerSnapiCommunication : IScannerCommunication
{
    // ── Осокоды CoreScanner ─────────────────────────────────────────────
    private const int RegisterForEvents = 1001;
    private const int GetScannersCmd = 5006;
    private const int DeviceAction = 6000;

    // Действия DeviceAction
    private const int BeepError = 1;
    private const int BeepWelcome = 5;
    private const int LedGreenOff = 42, LedGreenOn = 43;
    private const int LedYellowOn = 45, LedYellowOff = 46;
    private const int LedRedOn = 47, LedRedOff = 48;

    // Типы данных из события
    private const int DatatypeCode39 = 1;
    private const int DatatypeCode128 = 3;
    private const int DatatypeSscc = 15;
    private const int DatatypeDataMatrix = 27;

    // Теги XML из события
    private const string TagScannerId = "scannerID";
    private const string TagDataLabel = "datalabel";
    private const string TagDataType = "datatype";

    private readonly short[] _scannerTypes = { 1 }; // 1 — все типы сканеров
    private readonly CCoreScanner _coreScanner = new();

    private ScannerFunctionType _funcType;
    private ScannerFunctionType _prevFuncType;
    private _ICoreScannerEvents_BarcodeEventEventHandler? _barcodeHandler;
    private string _scannerId = "1";
    private bool _closed; // флаг, чтобы Close не звали дважды

    public bool IsConnect { get; private set; }

    /// <summary>Сканер прислал данные: (код, тип кода, текущая функция). Поток — не UI.</summary>
    public event Action<string, CodeType, ScannerFunctionType>? DataReceived;

    /// <summary>Сообщения для журнала: (уровень info/warn/error, текст).</summary>
    public event Action<string, string>? Log;

    public ScannerSnapiCommunication(ScannerFunctionType initialFunction = ScannerFunctionType.None)
        => _funcType = initialFunction;

    public Task<bool> ConnectAsync() => Task.Run(() =>
    {
        try
        {
            if (IsConnect) return true;

            _coreScanner.Open(0, _scannerTypes, (short)_scannerTypes.Length, out var openStatus);
            Log?.Invoke("info", $"CoreScanner открыт (status {openStatus})");

            FetchScannerInfo(out var infoXml, out var infoStatus);

            // Подписка на события ДО регистрации — порядок важен
            _barcodeHandler = OnBarcodeEvent;
            _coreScanner.BarcodeEvent += _barcodeHandler;

            var registerXml =
                "<inArgs><cmdArgs><arg-int>1</arg-int><arg-int>1</arg-int></cmdArgs></inArgs>";
            _coreScanner.ExecCommand(RegisterForEvents, ref registerXml, out _, out var regStatus);

            var scannerId = ExtractXmlElement(infoXml, TagScannerId);
            if (!string.IsNullOrEmpty(scannerId))
            {
                _scannerId = scannerId;
                IsConnect = true;
                _closed = false;
                SetLight(ScannerColorType.Green, true);
                PickScannerWelcome();
                Log?.Invoke("info", $"Сканер Zebra подключен, scannerID={_scannerId}");
            }
            else
            {
                Log?.Invoke("error",
                    $"Сканер Zebra не найден (status {infoStatus}, рег. событий {regStatus}). " +
                    "Проверьте USB и режим сканера (должен быть SNAPI, а не HID-KBW)");

                // Соединение с драйвером не оставляем висеть — иначе оно накапливается
                SafeClose();
            }
        }
        catch (Exception ex)
        {
            SafeClose();
            IsConnect = false;
            Log?.Invoke("error", $"Не удалось открыть CoreScanner: {ex.Message}");
        }

        return IsConnect;
    });

    private void FetchScannerInfo(out string outXml, out int status)
    {
        outXml = string.Empty;
        status = 1;
        try
        {
            var inXml = "<inArgs></inArgs>";
            _coreScanner.ExecCommand(GetScannersCmd, ref inXml, out outXml, out status);
        }
        catch (Exception ex)
        {
            Log?.Invoke("error", $"Запрос информации о сканере не удался: {ex.Message}");
        }
    }

    // Поток: COM-события CoreScanner, НЕ UI
    private void OnBarcodeEvent(short eventType, ref string scanData)
    {
        try
        {
            var scannerId = ExtractXmlElement(scanData, TagScannerId);
            var dataLabel = ExtractXmlElement(scanData, TagDataLabel);
            var dataType = ExtractXmlElement(scanData, TagDataType);

            // Чужой сканер (если их несколько) — игнорируем
            if (!string.IsNullOrEmpty(scannerId) && scannerId != _scannerId) return;

            var code = GetReadableScanDataLabel(dataLabel);
            if (string.IsNullOrEmpty(code)) return;

            if (!int.TryParse(dataType, out var typeKey))
            {
                Log?.Invoke("warn", $"Не удалось разобрать тип данных сканера: «{dataType}»");
                return;
            }

            switch (typeKey)
            {
                case DatatypeDataMatrix:
                    DataReceived?.Invoke(code, CodeType.DataMatrix, _funcType);
                    return;
                case DatatypeSscc:
                case DatatypeCode39:
                case DatatypeCode128:
                    DataReceived?.Invoke(code, CodeType.SSCC, _funcType);
                    return;
            }

            // Код не из Честного знака: возможно, это штрихкод-команда смены функции
            var funcType = TryParseFunctionType(code);
            if (funcType != ScannerFunctionType.None)
            {
                RefreshedScannerFunction(funcType);
                DataReceived?.Invoke(code, CodeType.None, _funcType);
            }
            else
            {
                Log?.Invoke("warn", $"Не удалось распознать код (тип {typeKey}): «{code}»");
                DataReceived?.Invoke(code, CodeType.None, _funcType);
            }
        }
        catch (Exception ex)
        {
            Log?.Invoke("error", $"Ошибка обработки события сканера: {ex.Message}");
        }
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

    public void SetLight(ScannerColorType color, bool isActive)
    {
        var parameter = (color, isActive) switch
        {
            (ScannerColorType.Red, true) => LedRedOn,
            (ScannerColorType.Red, false) => LedRedOff,
            (ScannerColorType.Green, true) => LedGreenOn,
            (ScannerColorType.Green, false) => LedGreenOff,
            (ScannerColorType.Yellow, true) => LedYellowOn,
            (ScannerColorType.Yellow, false) => LedYellowOff,
            _ => 0
        };
        if (parameter == 0) return;

        ExecAction(parameter);
    }

    public void PickScannerWelcome() => ExecAction(BeepWelcome);
    public void PickScannerError() => ExecAction(BeepError);

    private void ExecAction(int parameter)
    {
        try
        {
            var inXml =
                "<inArgs>" +
                $"<scannerID>{_scannerId}</scannerID>" +
                $"<cmdArgs><arg-int>{parameter}</arg-int></cmdArgs>" +
                "</inArgs>";
            _coreScanner.ExecCommand(DeviceAction, ref inXml, out _, out _);
        }
        catch (Exception ex)
        {
            Log?.Invoke("warn", $"Команда сканеру ({parameter}) не выполнена: {ex.Message}");
        }
    }

    public void Disconnect()
    {
        try
        {
            if (IsConnect)
            {
                SetLight(ScannerColorType.Green, false); // гасим зелёный ДО сигнала ошибки
                PickScannerError();
                SetLight(ScannerColorType.Red, true);

                SafeClose();

                IsConnect = false;
                Log?.Invoke("info", "Сканер Zebra отключен");
            }
        }
        catch (Exception ex)
        {
            IsConnect = false;
            Log?.Invoke("error", $"Ошибка отключения сканера: {ex.Message}");
        }

        Dispose();
    }

    /// <summary>Close с защитой от повторного вызова — сам падает, но глушим молча.</summary>
    private void SafeClose()
    {
        if (_closed) return;
        _closed = true;
        try
        {
            _coreScanner.Close(0, out _);
        }
        catch
        {
            // Повторный Close или драйвер уже недоступен — это нормальная ситуация
        }
    }

    public void Dispose()
    {
        if (_barcodeHandler is not null)
        {
            _coreScanner.BarcodeEvent -= _barcodeHandler;
            _barcodeHandler = null;
        }
    }

    private static string ExtractXmlElement(string xml, string tag)
    {
        try
        {
            var doc = new XmlDocument();
            doc.LoadXml(xml);
            var node = doc.DocumentElement?.GetElementsByTagName(tag)?.Item(0);
            return node?.InnerText ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    /// <summary>Hex-строка datalabel → читаемый текст ("30 41 ..." → "0A...").</summary>
    private static string GetReadableScanDataLabel(string scanDataLabel)
    {
        var sb = new StringBuilder();
        foreach (var number in scanDataLabel.Split(' '))
        {
            if (string.IsNullOrEmpty(number)) break;
            sb.Append((char)Convert.ToInt32(number, 16));
        }
        return sb.ToString();
    }
}
