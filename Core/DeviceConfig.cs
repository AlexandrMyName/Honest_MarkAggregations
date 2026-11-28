using System; 


namespace IKAMark.Utils.Aggregations.Core;


public class DeviceConfig
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DeviceKind Kind { get; set; } = DeviceKind.Scanner;
    public ScannerConnectionType ConnectionType { get; set; } = ScannerConnectionType.Snapi;

    public string Name { get; set; } = "Сканер";
    public string? ComPortName { get; set; }      // только для ComPort
    public int BaudRate { get; set; } = 9600;     // только для ComPort

    public int? DataMatrixLength { get; set; }    // опционально: проверка длины
    public int? SsccLength { get; set; }
    public bool IsEnabled { get; set; } = true; 
    public bool AutoConnect { get; set; } = true;

}
