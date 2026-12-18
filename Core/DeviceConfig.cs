using System; 


namespace IKAMark.Utils.Aggregations.Core;



public class DeviceConfig
{

    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public DeviceKind Kind { get; set; }
    public bool AutoConnect { get; set; }

    // Общие поля подключения
    public ScannerConnectionType ConnectionType { get; set; }
    public PrinterConnectionType PrinterType { get; set; } = PrinterConnectionType.TcpIp;

    // COM-порт (сканер)
    public string? ComPortName { get; set; }
    public int BaudRate { get; set; } = 9600;
    public int DataMatrixLength { get; set; }
    public int SsccLength { get; set; }

    // TCP/IP (принтер)
    public string? IpAddress { get; set; }
    public int Port { get; set; } = 9100;

    // Драйвер Windows (Godex/Zebra/TCS) — имя принтера в системе
    public string? PrinterName { get; set; }

    // Шаблон этикетки
    public string PrinterTemplate { get; set; } = "";
    public Guid? ActiveTemplateId { get; set; }
}