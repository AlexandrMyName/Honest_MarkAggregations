using IKAMark.Utils.Aggregations.Models.Aggregations;
using IKAMark.Utils.Aggregations.Models;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.IO;
using System;
using Refit;


namespace IKAMark.Utils.Aggregations.Services;


public interface IHonestSignClient
{ 

    /// <summary>
    /// Сырая информация о кодах из ЧЗ (cises-info): статус, тип, родитель. null — ЧЗ недоступен 
    /// </summary>
    /// <param name="codes"></param>
    /// <returns></returns>
    Task<List<CisesInfoResultDto>?> GetCisesInfoAsync(IReadOnlyCollection<string> codes);

    /// <summary>Отправка партии в HonestSign. Возвращает строки журнала (пустой список — не отправлено).</summary>
    Task<IReadOnlyList<string>> SendPartyAsync(Party party, IReadOnlyList<Aggregation> aggregations);

    /// <summary>Журнал отправок по партии.</summary>
    IReadOnlyList<string> GetJournal(string partyId);

    /// <summary>
    /// Проверка кодов на наличие родительской упаковки.
    /// Возвращает словарь «код → родительская упаковка».
    /// null — сервис недоступен, решение о загрузке принимать нельзя.
    /// </summary>
    Task<IReadOnlyDictionary<string, string>?> GetParentCodesAsync(IReadOnlyCollection<string> codes);

    /// <summary>
    /// Расформирование родительских упаковок в ЧЗ.
    /// null — успех; строка — текст ошибки для показа пользователю.
    /// </summary>
    Task<string?> DisbandAggregationsAsync(IReadOnlyCollection<string> parentCodes);
     
    /// <summary>
    /// Очистить журнал отправок по партии. Возвращает число удалённых записей 
    /// </summary>
    /// <param name="partyId"></param>
    /// <returns></returns>
    int ClearJournal(string partyId);

    /// <summary>
    /// Очистить журнал отправок целиком (все партии) 
    /// </summary>
    /// <returns></returns>
    int ClearJournalAll();

}



public class HonestSignClient : IHonestSignClient
{
    private readonly IHonestSignApi _api;
    private readonly ILogService _log;

    private readonly ConcurrentDictionary<string, List<string>> _journal = new();

    private static readonly string JournalPath =
        Path.Combine(AppContext.BaseDirectory, "honestsign_journal.txt");

    public HonestSignClient(IHonestSignApi api, ILogService log)
    {
        _api = api;
        _log = log;
    }


    public async Task<List<CisesInfoResultDto>?> GetCisesInfoAsync(IReadOnlyCollection<string> codes)
    {
        try
        {
            var response = await _api.GetCisesInfo(new CisesInfoRequestDto { Codes = codes.ToList() });
            return response;
        }
        catch (Exception ex)
        {
            _log.Error($"ЧЗ: не удалось получить информацию о кодах: {ex.Message}");
            return null; // null = ЧЗ недоступен: тот же контракт, что у GetParentCodesAsync
        }
    }
     
    public int ClearJournal(string partyId)
    {
        if (!_journal.TryRemove(partyId, out var removed))
        {
            // В памяти ничего нет:  в файле записи могли остаться с прошлых запусков
            removed = new List<string>();
        }

        var deleted = removed.Count + RewriteJournalFile(line => !line.Contains($"partyId={partyId}"));
        if (deleted > 0) _log.Info($"HonestSign: журнал по партии {partyId} очищен ({deleted} записей)");
        return deleted;
    }

    public int ClearJournalAll()
    {
        var total = _journal.Count;
        _journal.Clear();

        total += RewriteJournalFile(_ => false);
        _log.Info($"HonestSign: журнал очищен полностью ({total} записей)");
        return total;
    }

    /// <summary>
    /// Перезаписывает файл журнала, оставляя только строки, для которых predicate = true 
    /// </summary>
    /// <param name="keepLine"></param>
    /// <returns></returns>
    private static int RewriteJournalFile(Func<string, bool> keepLine)
    {
        if (!File.Exists(JournalPath)) return 0;

        string[] lines;
        try { lines = File.ReadAllLines(JournalPath); }
        catch { return 0; }

        var kept = lines.Where(keepLine).ToList();
        var deleted = lines.Length - kept.Count;

        if (deleted > 0)
        {
            try { File.WriteAllLines(JournalPath, kept); }
            catch { /* не сумели перезаписать — журнал в памяти всё равно очищен */ }
        }

        return deleted;
    }

    public async Task<IReadOnlyDictionary<string, string>?> GetParentCodesAsync(IReadOnlyCollection<string> codes)
    {

        try
        {

            var response = await _api.GetParentCodes(new ParentCodesRequest { Codes = codes.ToList() });
            _log.Info($"HonestSign: проверено кодов {codes.Count}, с родителем — {response.Parents.Count}");
            return response.Parents;
        }
        catch (ApiException ex)
        {
            _log.Error($"HonestSign: проверка кодов не удалась (HTTP {(int)ex.StatusCode}): {ex.Content}");
            return null;
        }
        catch (Exception ex)
        {
            _log.Error($"HonestSign: сервис недоступен при проверке кодов — {ex.Message}");
            return null;
        }
    }

    public async Task<string?> DisbandAggregationsAsync(IReadOnlyCollection<string> parentCodes)
    {
        try
        {
            var response = await _api.DisbandAggregations(
                new DisbandRequest { ParentCodes = parentCodes.ToList() });

            if (response.Status == "done")
            {
                _log.Info($"HonestSign: расформировано упаковок — {response.Disbanded}");
                return null;
            }

            var message = response.Errors.Count > 0
                ? string.Join("\n", response.Errors)
                : $"Сервис вернул статус «{response.Status}» без пояснений";

            _log.Error($"HonestSign: расформирование не выполнено — {message}");
            return message;
        }
        catch (ApiException ex)
        {
            var message = $"Сервис HonestSign вернул ошибку HTTP {(int)ex.StatusCode}";
            _log.Error($"{message}: {ex.Content}");
            return message;
        }
        catch (Exception ex)
        {
            var message = $"Сервис HonestSign недоступен: {ex.Message}";
            _log.Error(message);
            return message;
        }
    }


    public async Task<IReadOnlyList<string>> SendPartyAsync(Party party, IReadOnlyList<Aggregation> aggregations)
    {
        var request = ToRequest(party, aggregations);

        // 1. Обязательная проверка перед загрузкой
        CheckPartyResponse check;
        try
        {
            check = await _api.CheckParty(new CheckPartyRequest
            {
                PartyId = request.PartyId,
                Aggregations = request.Aggregations,
            });
        }
        catch (ApiException ex)
        {
            _log.Error($"HonestSign: проверка не пройдена (HTTP {(int)ex.StatusCode}): {ex.Content}");
            return Array.Empty<string>();
        }
        catch (Exception ex)
        {
            _log.Error($"HonestSign: сервис недоступен при проверке — {ex.Message}");
            return Array.Empty<string>();
        }

        if (!check.CanSend)
        {
            foreach (var error in check.Errors)
                _log.Error($"HonestSign: партия {party.Id} не прошла проверку — {error}");
            return Array.Empty<string>();
        }

        _log.Info($"HonestSign: проверка партии {party.Id} пройдена, отправляю {request.Aggregations.Count} агрегаций");

        // 2. Отправка 
        SendPartyResponse response;
        try
        {
            response = await _api.SendParty(request);
        }
        catch (ApiException ex)
        {
            _log.Error($"HonestSign: отправка отклонена (HTTP {(int)ex.StatusCode}): {ex.Content}");
            return Array.Empty<string>();
        }
        catch (Exception ex)
        {
            _log.Error($"HonestSign: сервис недоступен при отправке — {ex.Message}");
            return Array.Empty<string>();
        }

        if (response.Status != "accepted")
        {
            foreach (var error in response.Errors)
                _log.Error($"HonestSign: {error}");
            return Array.Empty<string>();
        }

        // 3. Журнал  
        var list = _journal.GetOrAdd(party.Id.ToString(), _ => new List<string>());
        var added = new List<string>();

        foreach (var agg in aggregations)
        {
            if (list.Any(l => l.Contains(agg.Code))) continue;

            var line = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] {agg.Code} ({agg.InternalCodes.Count} кодов) → принято сервисом (partyId={response.PartyId})";
            list.Add(line);
            added.Add(line);
        }

        if (added.Count > 0)
        {
            try { File.AppendAllLines(JournalPath, added); }
            catch { /* журнал не ломает отправку */ }
        }

        return added;
    }

    public IReadOnlyList<string> GetJournal(string partyId) =>
        _journal.TryGetValue(partyId, out var list) ? list.ToList() : new List<string>();

    private static SendPartyRequest ToRequest(Party party, IReadOnlyList<Aggregation> aggregations) => new()
    {
        PartyId = party.Id.ToString(),
        Gtin = party.Gtin,
        Name = party.Name,
        Aggregations = aggregations.Select(a => new AggregationApiDto
        {
            Code = a.Code,
            InternalCodes = a.InternalCodes ?? new List<string>(),
        }).ToList(),
    };
}


 