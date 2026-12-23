using IKAMark.Utils.Aggregations.Abstractions;
using IKAMark.Utils.Aggregations.Data.Repositories;
using IKAMark.Utils.Aggregations.Models;
using IKAMark.Utils.Aggregations.Models.Aggregations;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.Services;

/// <summary>Итог обработки одного скана.</summary>
public record ScanResult(
    bool Accepted,
    string Message,
    bool AggregationClosed = false,
    string? Sscc = null);

/// Результат выбора партии: начать, продолжить, только просмотр или занято 
public enum PartySelectResult { Activated, Resumed, ClosedView, Busy }

public interface IAggregationService : INotifyPropertyChanged
{
    ObservableCollection<Party> Parties { get; }
    ObservableCollection<string> ScannedCodes { get; }
    long? CurrentPartyId { get; }
    bool IsAggregationActive { get; }
    string? CurrentPartyName { get; }
    int ScannedCount { get; }

    /// Сколько коробов собрано в текущей партии 
    int ClosedAggregationsCount { get; }

    /// Сколько закрытых коробов у партии по её Id 
    int GetClosedAggregationsCount(string partyId);
    int MaxCodes { get; set; }

    Task LoadAsync();
    Task StartOrContinuePartyAsync(string name);
    Task<PartySelectResult> SelectPartyAsync(Party party);
    /// Убрать код из текущего короба (только если он там есть) 
    Task<ScanResult> RemoveCodeAsync(string code);

    /// <summary>Закрытые короба партии (для отображения в списке).</summary>
    Task<IReadOnlyList<Aggregation>> GetClosedAggregationsAsync(string partyId);

    // Последний закрытый короб партии (для режима просмотра) 
    Task<Aggregation?> GetLastClosedAggregationAsync(string partyId);

    /// Приостановить набор: короб остаётся в статусе Meeting, партия отпускается 
    Task PauseCurrentAsync(); 
    Task<Party?> CreatePartyAsync(string name, string cisesType, string gtin);
    Task<ScanResult> HandleScanAsync(string code);
    Task<ScanResult> CloseCurrentAsync();

    /// Код короба текущего агрегата: резервирует свободный SSCC при первом
    /// обращении и дальше всегда возвращает тот же — печать и закрытие
    /// используют один и тот же код 
    Task<(string?, bool)> GetFreeSSCCAndSetToParty(AggregationType type, string partyId); 
    Task<SSCC?> GetSSCCByCodeAsync(string code);

}

public class AggregationService : IAggregationService
{
    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "IKAMark", "aggregation_settings.json");

    private readonly IPartyRepository _parties;
    private readonly ISSCCRepository _ssccs;
    private readonly IAggregationRepository _aggregations;
    private readonly IHonestSignClient _honest;
    private readonly IDialogService _dialogs;
    private readonly ILogService _log;

    public long? CurrentPartyId => _currentParty?.Id;
    public ObservableCollection<Party> Parties { get; } = new();
    public ObservableCollection<string> ScannedCodes { get; } = new();
    private readonly Dictionary<string, int> _closedCounts = new();
    public int ClosedAggregationsCount =>
        _currentParty is null ? 0 : GetClosedAggregationsCount(_currentParty.Id.ToString());

    public int GetClosedAggregationsCount(string partyId) =>
        _closedCounts.TryGetValue(partyId, out var n) ? n : 0;
    public event PropertyChangedEventHandler? PropertyChanged;

    private AggregationSettings _settings = new();
    private readonly HashSet<string> _codes = new();  // коды текущего короба
    private HashSet<string> _partyCodes = new();      // коды уже закрытых коробов партии
    private Party? _currentParty;

    public AggregationService(
        IPartyRepository parties,
        IAggregationRepository aggregations,
        IHonestSignClient honest,
        IDialogService dialogs,
        ISSCCRepository ssccs,
        ILogService log)
    {
        _ssccs = ssccs;
        _parties = parties;
        _aggregations = aggregations;
        _honest = honest;
        _dialogs = dialogs;
        _log = log;
    }

    public bool IsAggregationActive => _currentParty is not null;
    public string? CurrentPartyName => _currentParty?.Name;
    public int ScannedCount => _codes.Count;

    public int MaxCodes
    {
        get => _settings.MaxCodes;
        set
        {
            var clamped = Math.Clamp(value, 1, 100_000);
            if (_settings.MaxCodes == clamped) return;
            _settings.MaxCodes = clamped;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(MaxCodes)));
            SaveSettings();
        }
    }

    public async Task<IReadOnlyList<Aggregation>> GetClosedAggregationsAsync(string partyId)
    {
        var aggregations = await _aggregations.GetFilteredAsync(
            partyId: partyId,
            type: AggregationType.Box);

        return aggregations
            .Where(a => a.Status == AggregationStatus.Complited)
            .OrderByDescending(a => a.DateTimeCreate)
            .ToList();
    }


    public async Task<SSCC?> GetSSCCByCodeAsync(string code)
    {
        var sscc = await _ssccs.GetByCodeAsync(code);
        return sscc;
    }

    /// <summary>
    /// Код короба текущего агрегата. Резерв идёт один раз: если у короба
    /// уже есть SSCC — возвращаем его, печатать и сохранять будет нечего нового.
    /// </summary>
    public async Task<(string?, bool)> GetFreeSSCCAndSetToParty(AggregationType type, string partyId)
    {
        if (_currentParty is null) return (null, false);

        var meeting = await FindMeetingAsync(_currentParty.Id.ToString());
        if (!string.IsNullOrEmpty(meeting?.Code))
        {   
            
            return (meeting.Code, true); // код уже назначен коробу — он же напечатан
        }
        
        var availableCount = await _ssccs.CountFreeAsync(type);
        if (availableCount == 0) return (null, false);

        var reserved = await _ssccs.ReserveAsync(partyId, type, count: 1);
        var code = reserved.FirstOrDefault()?.Code;
        if (code is null) return (code, false); 

        // назначаем SSCC коробу: с этого момента печать, подтверждение и закрытие — один код
        if (meeting is not null)
        {
            meeting.Code = code;
            await _aggregations.SaveAsync(meeting);
        }

        return (code, false);
    }

    public async Task LoadAsync()
    {
        if (IsAggregationActive) return;

        LoadSettings();
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(MaxCodes)));

        try
        {
            var list = await _parties.GetAllAsync();
            Parties.Clear();
            foreach (var p in list) Parties.Add(p);
        }
        catch (Exception ex)
        {
            _log.Error($"Не удалось загрузить партии из БД: {ex.Message}");
            return;
        }

        await RefreshPartyCountsAsync();

        var all = await _aggregations.GetAllAsync();
        var meetings = all.Where(a => a.Status != AggregationStatus.Complited).ToList();

        if (meetings.Count == 1)
        {
            var draft = meetings[0];
            var party = Parties.FirstOrDefault(p => p.Id.ToString() == draft.PartyId);
            if (party is not null)
            {
                RestoreDraft(party, draft);
                _partyCodes = await GetPartyCodesAsync(party);
                await RefreshPartyCountsAsync(_currentParty);
                NotifyAll();
                _log.Info($"Продолжаем агрегацию: партия «{party.Name}», кодов {_codes.Count}/{MaxCodes}");
            }
        }
        else if (meetings.Count > 1)
        {
            _log.Info($"Найдено незакрытых коробов: {meetings.Count} — выберите партию в списке, чтобы продолжить");
        }
    }

    public async Task StartOrContinuePartyAsync(string name)
    {
        name = name?.Trim();
        if (string.IsNullOrEmpty(name)) return;

        if (IsAggregationActive) { _log.Warn("Агрегация уже идёт — сначала закройте её"); return; }

        var party = Parties.FirstOrDefault(p => p.Name == name)
            ?? (await _parties.GetAllAsync(name)).FirstOrDefault();

        if (party is null)
        {
            _log.Warn($"Партия «{name}» не найдена — агрегация ведётся только по существующей партии");
            return;
        }

        await ActivateAsync(party);
    }

    public async Task<PartySelectResult> SelectPartyAsync(Party party)
    {
        if (party is null) return PartySelectResult.Busy;
        if (IsAggregationActive) return PartySelectResult.Busy;
        return await ActivateAsync(party);
    }
    
    public async Task<Aggregation?> GetLastClosedAggregationAsync(string partyId)
    {
        var aggregations = await _aggregations.GetFilteredAsync(
            partyId: partyId,
            type: AggregationType.Box);

        return aggregations
            .Where(a => a.Status == AggregationStatus.Complited)
            .OrderByDescending(a => a.DateTimeCreate)
            .FirstOrDefault();
    }

    public async Task PauseCurrentAsync()
    {
        if (_currentParty is null) return;

        var party = _currentParty;

        if (_codes.Count == 0)
        {
            _currentParty = null;
            NotifyAll();
            _log.Info($"Агрегация партии «{party.Name}» остановлена: кодов нет, короб не создавался");
            return;
        }

        await SaveMeetingAsync();

        var saved = _codes.Count;

        _codes      .Clear();
        ScannedCodes.Clear();
        _currentParty = null;

        await RefreshPartyCountsAsync();
        NotifyAll();
        _log.Info($"Агрегация приостановлена: партия «{party.Name}», кодов сохранено {saved}/{MaxCodes} — короб ждёт в БД");
    }

    // Вынести от сюда 
    public async Task<Party?> CreatePartyAsync(string name, string cisesType, string gtin)
    {

        name = name.Trim();
        if (string.IsNullOrEmpty(name)) return null;

        var effectiveGtin = cisesType == "КИТУ" ? "00000000000000" : gtin.Trim();

        var party = new Party
        {
            Name = name,
            Gtin = effectiveGtin,
            AggregationCisesType = cisesType,
            FileName = $"{name}.txt",
            DateCreate = DateTime.Now,
            DateProduction = DateTime.Now,
            StatusReason = PartyMarker.Source,
        };

        var added = await _parties.AddAsync(party);
        if (added is null)
        {
            _log.Error($"Не удалось создать партию «{name}»");
            return null;
        }

        added.RequiedDataMatrixCount = MaxCodes;
        await _parties.UpdateAsync(added);

        Parties.Add(added);
        _log.Info($"Партия «{name}» создана ({cisesType}, GTIN {effectiveGtin})");
        return added;
    }


    public async Task<ScanResult> RemoveCodeAsync(string code)
    {
        code = code?.Trim() ?? "";
        if (code.Length == 0)
            return new ScanResult(false, "Пустой код");

        if (!IsAggregationActive)
            return new ScanResult(false, "Нет активной агрегации");

        if (!_codes.Contains(code))
        {
            if (_partyCodes.Contains(code))
                return new ScanResult(false, "Код в закрытом коробе этой партии — оттуда не убираем");
            return new ScanResult(false, "Этого кода нет в текущем коробе");
        }

        _codes.Remove(code);
        ScannedCodes.Remove(code);
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ScannedCount)));

        await SaveMeetingAsync();
        return new ScanResult(true, $"Удалён: осталось {ScannedCount}/{MaxCodes}");
    }


    public async Task<ScanResult> HandleScanAsync(string code)
    {

        code = code?.Trim() ?? "";

        if (code.Length == 0)
            return new ScanResult(false, "Пустой код");

        if (!IsAggregationActive)
            return new ScanResult(false, "Сначала выберите партию");

        if (_codes.Count >= MaxCodes)
            return new ScanResult(false, "Агрегация заполнена — закройте её");

        if (_codes.Contains(code))
            return new ScanResult(false, $"Код уже в коробе: {ScannedCount}/{MaxCodes} — для удаления переключитесь в «Удаление»");
        
        var existing = await _aggregations.FindAggregationByCodeAsync(code);
        if (existing is not null){
            var owner = Parties.FirstOrDefault(p => p.Id.ToString() == existing.PartyId)?.Name ?? "другой партии";
            var status = existing.Status == AggregationStatus.Complited ? "закрытом" : "незакрытом";
            return new ScanResult(false, $"Код уже в коробе {existing.Code} партии «{owner}»");
        }

        var parents = await _honest.GetParentCodesAsync(new[] { code });

        if (parents is null){
            return new ScanResult(false, "Ошибка проверки кода в честном знаке — код не добавлен. Смотрите ответ от сервиса HonestSign в консоле");
        }
        
        if (parents.TryGetValue(code, out var parent))
            return new ScanResult(false, $"Код уже агрегирован в {parent}. Сначала расформируйте упаковку");

        _codes.Add(code);
        ScannedCodes.Insert(0, code);
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ScannedCount)));

        await SaveMeetingAsync();

        return new ScanResult(true, $"Добавлен {ScannedCount}/{MaxCodes}");
    }


    public async Task<ScanResult> CloseCurrentAsync()
    {
        if (_currentParty is null || _codes.Count == 0)
            return new ScanResult(false, "Нет активной агрегации");

        if (_codes.Count < MaxCodes)
            return new ScanResult(false, $"Закрыть можно только полную агрегацию: {_codes.Count}/{MaxCodes}");

        var party = _currentParty;

        var meeting = await FindMeetingAsync(party.Id.ToString());

        var sscc = meeting?.Code;

        if (string.IsNullOrEmpty(sscc)){
            // страховка: короб закрывают без последовательности печати — резервируем код здесь
            var reserved = await _ssccs.ReserveAsync(party.Id.ToString(), AggregationType.Box, count: 1);
            sscc = reserved.FirstOrDefault()?.Code;
        }

        if (string.IsNullOrEmpty(sscc))
            return new ScanResult(false, "Нет свободного SSCC — короб не закрыт");

        if (meeting is not null)
        {
            meeting.Code = sscc;
            meeting.Status = AggregationStatus.Complited;
            meeting.InternalCodes = _codes.ToList();
            meeting.InternalCodesCount = _codes.Count;
            await _aggregations.SaveAsync(meeting);
        }
        else
        {
            var final = new Aggregation
            {
                Code = sscc,
                DateTimeCreate = DateTime.Now,
                Type = AggregationType.Box,
                Status = AggregationStatus.Complited,
                InternalCodes = _codes.ToList(),
                InternalCodesCount = _codes.Count,
                PartyId = party.Id.ToString(),
            };
            await _aggregations.SaveAsync(final);
        }

        var sent = await _honest.SendPartyAsync(party, new[] { meeting ?? new Aggregation { Code = sscc, InternalCodes = _codes.ToList() } });
        if (sent.Count == 0)
            _log.Warn($"ЧЗ: агрегация {sscc} не отправлена — короб сохранён в БД, повторите отправку через журнал");

        // Печать здесь не нужна: этикетка уже напечатана при сканировании
        // последнего кода (StartClosingSequenceAsync во вьюмодели).
        // Повторная печать — через RePrintCommand с тем же кодом.

        foreach (var code in _codes.ToList()) _partyCodes.Add(code);

        // Партия ОСТАЁТСЯ активной: счётчик обнуляется, агрегируем следующий короб
        _codes.Clear();
        ScannedCodes.Clear();

        await RefreshPartyCountsAsync();
        NotifyAll();
        _log.Info($"Короб {sscc} закрыт ({meeting?.InternalCodesCount ?? 0} кодов) — партия «{party.Name}», собрано коробов: {ClosedAggregationsCount}. Набирайте следующий");
        return new ScanResult(true, "Агрегация закрыта", AggregationClosed: true, Sscc: sscc);
    }


    private async Task RefreshPartyCountsAsync(Party? active = null)
    {
        foreach (var p in Parties)
        {
            var aggregations = await _aggregations.GetFilteredAsync(
                partyId: p.Id.ToString(),
                type: AggregationType.Box);
            _closedCounts[p.Id.ToString()] = aggregations.Count(a => a.Status == AggregationStatus.Complited);

            var closedFact = aggregations
                .Where(a => a.Status == AggregationStatus.Complited)
                .Sum(a => a.InternalCodes?.Count ?? 0);

            var fact = closedFact;

            var meeting = aggregations.FirstOrDefault(a => a.Status != AggregationStatus.Complited);
            if (meeting != null)
                fact += meeting.InternalCodes?.Count ?? 0;

            if (active is not null && p.Id == active.Id)
                fact = Math.Max(fact, closedFact + _codes.Count);

            p.FactDataMatrixCount = fact;

            if (p.RequiedDataMatrixCount <= 0)
                p.RequiedDataMatrixCount = MaxCodes > 0 ? MaxCodes : 1;
        }
    }


    private async Task<PartySelectResult> ActivateAsync(Party party)
    {
        var meeting = await FindMeetingAsync(party.Id.ToString());
        if (meeting is not null)
        {
            RestoreDraft(party, meeting);
            _partyCodes = await GetPartyCodesAsync(party);
            NotifyAll();
            _log.Info($"Агрегация возобновлена: партия «{party.Name}», продолжаем с {_codes.Count}/{MaxCodes}");
            return PartySelectResult.Resumed;
        }

        _currentParty = party;
        _codes.Clear();
        ScannedCodes.Clear();
        _partyCodes = await GetPartyCodesAsync(party);
        NotifyAll();
        _log.Info($"Агрегация начата: партия «{party.Name}», до {MaxCodes} кодов (собрано коробов: {GetClosedAggregationsCount(party.Id.ToString())})");
        return PartySelectResult.Activated;
    }


    private void RestoreDraft(Party party, Aggregation meeting)
    {
        _currentParty = party;
        _codes.Clear();
        ScannedCodes.Clear();

        foreach (var code in meeting.InternalCodes ?? new List<string>())
        {
            _codes.Add(code);
            ScannedCodes.Insert(0, code);
        }
    }

    private async Task<Aggregation?> FindMeetingAsync(string partyId)
        => await _aggregations.GetMeetingByPartyAsync(partyId);

    private async Task SaveMeetingAsync()
    {
        var party = _currentParty!;
        var meeting = await FindMeetingAsync(party.Id.ToString());

        if (meeting is null)
        {
            // SSCC назначается позже — при первой печати кода короба
            // (GetFreeSSCCAndSetToParty), чтобы печать и закрытие делили один код
            meeting = new Aggregation
            {
                Code = "",
                DateTimeCreate = DateTime.Now,
                Type = AggregationType.Box,
                Status = AggregationStatus.Meeting,
                PartyId = party.Id.ToString(),
            };
        }

        meeting.InternalCodes = _codes.ToList();
        meeting.InternalCodesCount = _codes.Count;
        await _aggregations.SaveAsync(meeting);
    }

    private async Task<HashSet<string>> GetPartyCodesAsync(Party party)
    {
        var closed = await _aggregations.GetFilteredAsync(
            partyId: party.Id.ToString(),
            type: AggregationType.Box);

        return closed
            .Where(a => a.Status == AggregationStatus.Complited)
            .SelectMany(a => a.InternalCodes ?? new List<string>())
            .ToHashSet();
    }

    private void NotifyAll()
    {
        foreach (var name in new[] { nameof(IsAggregationActive), nameof(CurrentPartyName), nameof(ScannedCount), nameof(ClosedAggregationsCount) })
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    private void LoadSettings()
    {
        try
        {
            if (!File.Exists(SettingsPath)) return;
            _settings = JsonSerializer.Deserialize<AggregationSettings>(File.ReadAllText(SettingsPath))
                ?? new AggregationSettings();
        }
        catch { _settings = new AggregationSettings(); }
    }

    private void SaveSettings()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(_settings));
        }
        catch (Exception ex) { _log.Error($"Не удалось сохранить настройки: {ex.Message}"); }
    }
}
