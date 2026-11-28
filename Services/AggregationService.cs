using IKAMark.Utils.Aggregations.Data.Repositories;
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
using System.Threading;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.Services;

/// <summary>Итог обработки одного скана.</summary>
public record ScanResult(
    bool Accepted,
    string Message,
    bool AggregationClosed = false,
    string? Sscc = null);

public interface IAggregationService : INotifyPropertyChanged
{
    ObservableCollection<Party> Parties { get; }
    ObservableCollection<string> ScannedCodes { get; }

    bool IsAggregationActive { get; }
    string? CurrentPartyName { get; }
    int ScannedCount { get; }

    int MaxCodes { get; set; }

    Task LoadAsync();
    Task StartOrContinuePartyAsync(string name);
    Task SelectPartyAsync(Party party);

    /// <summary>Приостановить набор: короб остаётся в статусе Meeting, партия отпускается.</summary>
    Task PauseCurrentAsync();

    Task<Party?> CreatePartyAsync(string name, string cisesType, string gtin);
    Task<ScanResult> HandleScanAsync(string code);
    Task<ScanResult> CloseCurrentAsync();
}

public class AggregationService : IAggregationService
{
    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "IKAMark", "aggregation_settings.json");

    private readonly IPartyRepository _parties;
    private readonly IAggregationRepository _aggregations;
    private readonly IHonestSignClient _honest;
    private readonly IPrinterService _printer;
    private readonly IBoxCodeProvider _boxCodes;
    private readonly IDialogService _dialogs;
    private readonly ILogService _log;

    public ObservableCollection<Party> Parties { get; } = new();
    public ObservableCollection<string> ScannedCodes { get; } = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    private AggregationSettings _settings = new();
    private readonly HashSet<string> _codes = new();  // коды текущего короба
    private HashSet<string> _partyCodes = new();      // коды уже закрытых коробов партии
    private Party? _currentParty;

    public AggregationService(
        IPartyRepository parties,
        IAggregationRepository aggregations,
        IHonestSignClient honest,
        IPrinterService printer,
        IBoxCodeProvider boxCodes,
        IDialogService dialogs,
        ILogService log)
    {
        _parties = parties;
        _aggregations = aggregations;
        _honest = honest;
        _printer = printer;
        _boxCodes = boxCodes;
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

    public async Task LoadAsync()
    {
        if (IsAggregationActive) return; // повторный вход на экран — ничего не перечитываем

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

        // Незавершённый короб (Meeting) после перезапуска — продолжаем набор
        var draft = await FindMeetingAsync();
        if (draft is null) return;

        var party = Parties.FirstOrDefault(p => p.Id.ToString() == draft.PartyId);
        if (party is null)
        {
            _log.Warn($"Агрегация {draft.Code} в наборе без партии в БД — набор сброшен");
            await _aggregations.DeleteAsync(draft.Id);
            return;
        }

        RestoreDraft(party, draft);
        _partyCodes = await GetPartyCodesAsync(party);
        NotifyAll();
        _log.Info($"Продолжаем агрегацию: партия «{party.Name}», кодов {_codes.Count}/{MaxCodes}");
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

    public async Task SelectPartyAsync(Party party)
    {
        if (party is null || IsAggregationActive) return;
        await ActivateAsync(party);
    }

    /// <summary>
    /// Пауза: короб остаётся в БД в статусе Meeting, партия отпускается.
    /// Вернуться — выбрать ту же партию: набор продолжится с места остановки.
    /// </summary>
    public async Task PauseCurrentAsync()
    {
        if (_currentParty is null) return;

        var party = _currentParty;
        await SaveMeetingAsync(); // контрольная запись: в БД уже лежит актуальный состав

        var saved = _codes.Count;

        _codes.Clear();
        ScannedCodes.Clear();
        _currentParty = null;

        NotifyAll();
        _log.Info($"Агрегация приостановлена: партия «{party.Name}», кодов сохранено {saved}/{MaxCodes} — короб ждёт в БД");
    }

    public async Task<Party?> CreatePartyAsync(string name, string cisesType, string gtin)
    {
        name = name.Trim();
        if (string.IsNullOrEmpty(name)) return null;

        // КИТУ: GTIN прописывается нулями
        var effectiveGtin = cisesType == "КИТУ" ? "00000000000000" : gtin.Trim();

        var party = new Party
        {
            Name = name,
            Gtin = effectiveGtin,
            AggregationCisesType = cisesType, // КИГУ / КИН / КИТУ
            FileName = $"{name}.txt",
            DateCreate = DateTime.Now,
            DateProduction = DateTime.Now,
        };

        var added = await _parties.AddAsync(party);
        if (added is null)
        {
            _log.Error($"Не удалось создать партию «{name}»");
            return null;
        }

        Parties.Add(added);
        _log.Info($"Партия «{name}» создана ({cisesType}, GTIN {effectiveGtin})");
        return added;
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
            return new ScanResult(false, "Дубликат: код уже в этом коробе");

        if (_partyCodes.Contains(code))
            return new ScanResult(false, "Дубликат: код уже в закрытом коробе этой партии");

        // Проверка в ЧЗ: не сидит ли код уже в какой-то упаковке
        var parents = await _honest.GetParentCodesAsync(new[] { code });
        if (parents is null)
            return new ScanResult(false, "Честный знак недоступен — код не добавлен, попробуйте позже");

        if (parents.TryGetValue(code, out var parent))
            return new ScanResult(false, $"Код уже агрегирован в {parent}. Сначала расформируйте упаковку");

        _codes.Add(code);
        ScannedCodes.Insert(0, code);
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ScannedCount)));

        // Запись Meeting после каждого кода: перезапуск программы набор не потеряет
        await SaveMeetingAsync();

        if (_codes.Count >= MaxCodes)
            return await CloseCurrentAsync();

        return new ScanResult(true, $"Добавлен {ScannedCount}/{MaxCodes}");
    }

    public async Task<ScanResult> CloseCurrentAsync()
    {
        if (_currentParty is null || _codes.Count == 0)
            return new ScanResult(false, "Нет активной агрегации");

        if (_codes.Count < MaxCodes)
            return new ScanResult(false, $"Закрыть можно только полную агрегацию: {_codes.Count}/{MaxCodes}");

        var party = _currentParty;

        var meeting = await FindMeetingAsync();
        var sscc = meeting?.Code ?? await _boxCodes.GetNextBoxCodeAsync();

        var aggregation = new Aggregation
        {
            Code = sscc,
            DateTimeCreate = DateTime.Now,
            Type = AggregationType.Box,          // ← свери: тип «короб» в твоём AggregationType
            Status = AggregationStatus.Complited, // короб собран, дальше — отправка в СУЗ
            InternalCodes = _codes.ToList(),
            InternalCodesCount = _codes.Count,
            PartyId = party.Id.ToString(),
        };

        // 1. Отправка в ЧЗ: проверка → отправка → журнал (внутри твоего клиента)
        var sent = await _honest.SendPartyAsync(party, new[] { aggregation });
        if (sent.Count == 0)
            _log.Warn($"ЧЗ: агрегация {sscc} не отправлена — короб сохранён в БД, повторите отправку через журнал");

        // 2. Печать этикетки короба
        try { await _printer.PrintAggregationLabelAsync(sscc, aggregation.InternalCodes); }
        catch (Exception ex) { _log.Error($"Принтер: {ex.Message}"); }

        // 3. Фиксация в БД и разбор записи Meeting
        await _aggregations.SaveAsync(aggregation);
        if (meeting is not null && meeting.Id != aggregation.Id)
            await _aggregations.DeleteAsync(meeting.Id);

        foreach (var code in aggregation.InternalCodes) _partyCodes.Add(code);

        _codes.Clear();
        ScannedCodes.Clear();
        _currentParty = null;

        NotifyAll();
        _log.Info($"Агрегация закрыта: {sscc} ({aggregation.InternalCodesCount} кодов)");
        return new ScanResult(true, "Агрегация закрыта", AggregationClosed: true, Sscc: sscc);
    }

    // Вспомогательное  

    /// <summary>Активация партии: чужая запись Meeting — с подтверждением, своя — продолжение набора.</summary>
    private async Task ActivateAsync(Party party)
    {
        var foreign = await FindMeetingAsync();
        if (foreign is not null && foreign.PartyId != party.Id.ToString())
        {
            var owner = Parties.FirstOrDefault(p => p.Id.ToString() == foreign.PartyId)?.Name
                        ?? foreign.PartyId;

            var ok = await _dialogs.ConfirmAsync(
               "Сбросить незакрытый короб?",
               $"У партии «{owner}» остался незакрытый короб ({foreign.InternalCodesCount} кодов).\n" +
               "Начать новую партию и сбросить его?");

            if (!ok) return;

            await _aggregations.DeleteAsync(foreign.Id);
            _log.Warn($"Агрегация в наборе партии «{owner}» сброшена");
        }

        _currentParty = party;
        _codes.Clear();
        ScannedCodes.Clear();

        // Своя запись Meeting — продолжаем набор с места остановки
        var meeting = await FindMeetingAsync();
        if (meeting is not null && meeting.PartyId == party.Id.ToString())
        {
            RestoreDraft(party, meeting);
            _log.Info($"Агрегация возобновлена: партия «{party.Name}», продолжаем с {_codes.Count}/{MaxCodes}");
        }

        _partyCodes = await GetPartyCodesAsync(party);
        NotifyAll();
        _log.Info($"Агрегация начата: партия «{party.Name}», до {MaxCodes} кодов");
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

    private async Task<Aggregation?> FindMeetingAsync()
    {
        // GetFilteredAsync не фильтрует по статусу — берём всё и режем в памяти.
        // Запись Meeting всегда одна, объём небольшой.
        var all = await _aggregations.GetAllAsync();
        return all.FirstOrDefault(a => a.Status == AggregationStatus.Meeting);
    }

    private async Task SaveMeetingAsync()
    {
        var party = _currentParty!;
        var meeting = await FindMeetingAsync();

        if (meeting is null)
        {
            // Запись Meeting получает свой код короба один раз и сохраняет его до закрытия
            meeting = new Aggregation
            {
                Code = await _boxCodes.GetNextBoxCodeAsync(),
                DateTimeCreate = DateTime.Now,
                Type = AggregationType.Box,           // ← свери
                Status = AggregationStatus.Meeting,   // короб в наборе
                PartyId = party.Id.ToString(),
            };
        }

        meeting.InternalCodes = _codes.ToList();
        meeting.InternalCodesCount = _codes.Count;
        await _aggregations.SaveAsync(meeting); // upsert: Id != 0 → Update, 0 → Add
    }

    private async Task<HashSet<string>> GetPartyCodesAsync(Party party)
    {
        var closed = await _aggregations.GetFilteredAsync(
            partyId: party.Id.ToString(),
            type: AggregationType.Box /* ← свери */);

        return closed
            .Where(a => a.Status != AggregationStatus.Meeting) // все, кроме собирающихся
            .SelectMany(a => a.InternalCodes ?? new List<string>())
            .ToHashSet();
    }

    private void NotifyAll()
    {
        foreach (var name in new[] { nameof(IsAggregationActive), nameof(CurrentPartyName), nameof(ScannedCount) })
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




/// <summary>
/// Выдаёт код родительской упаковки (SSCC короба).
/// Сейчас — заглушка; в будущем обращение к серверу за кодом 
/// </summary>
public interface IBoxCodeProvider
{
    Task<string> GetNextBoxCodeAsync(CancellationToken ct = default);
}

// ЗАГЛУШКА: счётчик с префиксом. Точка для подключения сервера кодов 
public class BoxCodeProviderStub : IBoxCodeProvider
{
    private int _counter;

    public Task<string> GetNextBoxCodeAsync(CancellationToken ct = default)
    {
        Interlocked.Increment(ref _counter);
        return Task.FromResult($"STUB-{_counter:D6}");
    }
}
