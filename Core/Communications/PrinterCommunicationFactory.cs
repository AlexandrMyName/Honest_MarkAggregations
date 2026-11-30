using IKAMark.Utils.Aggregations.Abstractions; 


namespace IKAMark.Utils.Aggregations.Core.Communications;


public static class PrinterCommunicationFactory
{
    public static IPrinterCommunication Create(DeviceConfig config)
    {
        return config.PrinterType switch
        {
            PrinterConnectionType.TcpIp =>
                new TcpPrinterCommunication(config.IpAddress ?? "", config.Port, config.PrinterTemplate),

            PrinterConnectionType.GodexDriver =>
                new GodexDriverCommunication(config.PrinterName ?? ""),

            PrinterConnectionType.ZebraDriver =>
                new ZebraDriverCommunication(config.PrinterName ?? ""),

            PrinterConnectionType.WindowsRaw =>
                new WindowsRawPrinterCommunication(config.PrinterName ?? ""),

            _ => throw new System.ArgumentException($"Неизвестный тип принтера: {config.PrinterType}")
        };
    }
}
