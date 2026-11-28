using System.Collections.Generic;
using System.Threading.Tasks; 


namespace IKAMark.Utils.Aggregations.Services;


public interface IPrinterService
{
    /// <summary>
    /// Отправить этикетку агрегации на принтер (код короба + состав) 
    /// </summary>
    /// <param name="sscc"></param>
    /// <param name="codes"></param>
    /// <returns></returns>
    Task PrintAggregationLabelAsync(string sscc, IReadOnlyCollection<string> codes);
}

/// <summary>
/// ЗАГЛУШКА принтера: пишет в журнал и завершается. Точка для подключения реального драйвера 
/// </summary>
public class PrinterStubService : IPrinterService
{
    private readonly ILogService _log;

    public PrinterStubService(ILogService log) => _log = log;

    public Task PrintAggregationLabelAsync(string sscc, IReadOnlyCollection<string> codes)
    {
        _log.Info($"[Принтер-заглушка] Этикетка агрегации {sscc}: {codes.Count} кодов");
        return Task.CompletedTask;
    }
}
