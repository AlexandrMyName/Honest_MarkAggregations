using IKAMark.Utils.Aggregations.Models.Aggregations;
using IKAMark.Utils.Aggregations.Data.Repositories;
using IKAMark.Utils.Aggregations.Services;
using IKAMark.Utils.Aggregations.Mapping;
using IKAMark.Utils.Aggregations.Models;
using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reactive.Subjects; 
using System.Threading.Tasks;
using System.Reactive.Linq;
using System.Threading;
using System.Reactive;
using System.Linq;
using System.Text;
using ReactiveUI;
using System.IO;
using System;


namespace IKAMark.Utils.Aggregations.ViewModels;


public class ImportViewModel : ViewModelBase
{

    public ImportViewModel(
       IAggregationRepository databaseService,
       IPartyService parties,
       IHonestSignClient honestSign,
       ILogService log,
       IDialogService dialogs,
       INavigationService navigation) : base(navigation)
    {

        _databaseService = databaseService;
        _parties         = parties;
        _honestSign      = honestSign;
        _log             = log;
        _dialogs         = dialogs;

        ClearJournalCommand = ReactiveCommand.CreateFromTask(ClearJournalAsync);
        DeletePartyCommand  = ReactiveCommand.CreateFromTask(DeletePartyAsync);
        ClearConsoleCommand = ReactiveCommand.Create(() => { Logs.Clear(); });

        // Канал для CanExecute: стартуем с «можно»
        var canExecute = new BehaviorSubject<bool>(true);

        SelectFilesCommand      = ReactiveCommand.CreateFromTask(          SelectFilesAsync, canExecute);
        SendToHonestSignCommand = ReactiveCommand.CreateFromTask(SendToHonestSignAsync, canExecute);
        RefreshCommand          = ReactiveCommand.CreateFromTask(()    => RefreshPartiesAsync(), canExecute);

        var busy = Observable.Merge(
            SelectFilesCommand.IsExecuting,
            SendToHonestSignCommand.IsExecuting,
            RefreshCommand.IsExecuting);

        // Индикатор: что-то выполняется — заняты
        busy.ToProperty(this, x => x.IsBusy, out _isBusy);

        // Гасим команды, пока что-то выполняется
        busy
           .Select(b => !b)
           .ObserveOn(RxApp.MainThreadScheduler)
           .Subscribe(canExecute.OnNext);

        // Первичное наполнение таблицы партий
        _ = RefreshPartiesAsync();
    }


    private readonly IAggregationRepository _databaseService;
    private readonly IPartyService _parties;
    private readonly IHonestSignClient _honestSign;
    private readonly ILogService _log;
    private readonly IDialogService _dialogs;

    /// <summary>
    /// Журнал общий для всего приложения
    /// </summary>
    public ObservableCollection<string> Logs => _log.Logs;

    /// <summary>
    /// Партии с учётом фильтра — содержимое таблицы 
    /// </summary>
    public ObservableCollection<PartyRow> FilteredParties { get; } = new();

    /// <summary>
    /// Состав выбранной партии по типам (нулевые типы не показываются) 
    /// </summary>
    public ObservableCollection<TypeStatItem> PartyTypeStats { get; } = new();

    /// <summary>
    ///  Журнал отправленных в HonestSign агрегаций выбранной партии 
    /// </summary>
    public ObservableCollection<string> SentJournal { get; } = new();

    private string _partyFilter = string.Empty;
    public string PartyFilter
    {
        get => _partyFilter;
        set { this.RaiseAndSetIfChanged(ref _partyFilter, value); _ = RefreshPartiesAsync(); }
    }

    private PartyRow? _selectedPartyRow;
    public PartyRow? SelectedPartyRow
    {
        get => _selectedPartyRow;
        set { this.RaiseAndSetIfChanged(ref _selectedPartyRow, value); RefreshPartyDetails(); }
    }
    private readonly ObservableAsPropertyHelper<bool> _isBusy;
    public bool IsBusy => _isBusy.Value;


    public ReactiveCommand<Unit, Unit> SelectFilesCommand { get; }
    public ReactiveCommand<Unit, Unit> SendToHonestSignCommand { get; }
    public ReactiveCommand<Unit, Unit> RefreshCommand { get; }
    public ReactiveCommand<Unit, Unit> DeletePartyCommand { get; } 
    public ReactiveCommand<Unit, Unit> ClearConsoleCommand { get; }  
    public ReactiveCommand<Unit, Unit> ClearJournalCommand { get; }

    private async Task ClearJournalAsync()
    {

        var row = SelectedPartyRow;
        if (row is null) return;

        var confirmed = await _dialogs.ConfirmAsync(
            "Очистка журнала",
            $"Удалить все записи журнала отправки по партии «{row.Name}»?\nСама партия и её агрегации не затрагиваются.");

        if (!confirmed) return;

        _honestSign.ClearJournal(row.Party.Id.ToString());
        RefreshPartyDetails();
    }


    private async Task DeletePartyAsync()
    {
        var row = SelectedPartyRow;
        if (row is null) return;

        var confirmed = await _dialogs.ConfirmAsync(
            "Удаление партии",
            $"Удалить партию «{row.Name}» (Id {row.Id}) и все её агрегации ({row.AggregationsCount})?\nДействие необратимо.");

        if (!confirmed) return;

        var ok = await _parties.DeletePartyAsync(row.Id);
        if (ok)
        {
            SelectedPartyRow = null;
            await RefreshPartiesAsync();
        }
    }
     

    private readonly SemaphoreSlim _refreshGate = new(1, 1); 
    private async Task RefreshPartiesAsync()
    {

        if (!await _refreshGate.WaitAsync(0)) return;

        try
        {
            await _parties.ReloadAsync(_partyFilter);
            await LoadAggregationCountsAsync();
        }
        catch (Exception ex)
        {
            _log.Error($"Ошибка загрузки партий: {ex.Message}");
        }
        finally
        {
            _refreshGate.Release();
        }
    }

    // Считает по каждой партии число агрегаций и кодов (одним запросом)
    private async Task LoadAggregationCountsAsync()
    {
        List<Aggregation> all;
        try
        {
            all = await _databaseService.GetFilteredAsync(null, null, null);
        }
        catch (Exception ex)
        {
            _log.Error($"Ошибка загрузки агрегаций: {ex.Message}");
            all = new List<Aggregation>();
        }

        var byParty = all
            .Where(a => !string.IsNullOrEmpty(a.PartyId))
            .GroupBy(a => a.PartyId)
            .ToDictionary(g => g.Key, g => g.ToList());

        FilteredParties.Clear();
        foreach (var party in _parties.Parties)
        {
            byParty.TryGetValue(party.Id.ToString(), out var aggs);
            FilteredParties.Add(new PartyRow(party, aggs ?? new List<Aggregation>()));
        }
    }


    private async Task SelectFilesAsync()
    {

        var files = await _dialogs.PickTextFilesAsync();
        if (files == null || files.Count == 0) return;

        // Название партии — один раз, до загрузки всех файлов
        var name = await _dialogs.PromptTextAsync("Название партии", "Например: Партия от 28.11");
        if (string.IsNullOrWhiteSpace(name)){
            _log.Warn("Загрузка отменена: не указано название партии");
            return;
        }

        // Чтение всех файлов (в память, без записи в БД)  
        var parsedFiles = new List<(string FileName, List<string> Codes)>();

        foreach (var file in files)
        {

            var fileName = Path.GetFileName(file.Path.LocalPath);
            if (!fileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)){
                _log.Warn($"Пропущено: {fileName} (неверный тип файла)");
                continue;
            }

            try
            {

                // Читаем весь файл в память и определяем кодировку:
                // UTF-16 (BOM или нулевые байты) — частый формат выгрузок из 1С и Windows-программ
                await using var stream = await file.OpenReadAsync();
                using var ms = new MemoryStream();
                await stream.CopyToAsync(ms);
                var bytes = ms.ToArray();

                Encoding encoding;
                if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
                    encoding = Encoding.Unicode;                 // UTF-16 LE по BOM
                else if (bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF)
                    encoding = Encoding.BigEndianUnicode;        // UTF-16 BE по BOM
                else if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
                    encoding = new UTF8Encoding(false);          // UTF-8 с BOM — читаем без него
                else if (bytes.Take(20).Count(b => b == 0) > 5)
                    encoding = Encoding.Unicode;                 // UTF-16 без BOM (нули через символ)
                else encoding = Encoding.UTF8;  

                var text = encoding.GetString(bytes);
                var internalCodes = text
                    .Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(l => l.Replace("\0", "").Trim())
                    .Where(l => l.Length > 0)
                    .ToList();

                if (internalCodes.Count == 0)
                {
                    _log.Warn($"Пропущено: {fileName} (нет кодов — пустой файл или нечитаемая кодировка)");
                    continue;
                }

                parsedFiles.Add((fileName, internalCodes));
            }
            catch (Exception ex)
            {
                _log.Error($"Ошибка чтения {fileName}: {ex.Message}");
            }
        }

        if (parsedFiles.Count == 0)
        {
            _log.Warn("Нет ни одного файла с кодами — загрузка отменена");
            return;
        }

        // Этап 2. Проверка на дубликаты (внутри файлов + против БД)
        HashSet<string> duplicates;
         
        try{
            duplicates = await FindDuplicatesAsync(parsedFiles); 
        }
        catch (Exception ex)
        {
            _log.Error($"Не удалось проверить дубликаты: {ex.Message}");
            return;
        } 

        // Если есть дубликаты в БД. Вывести окно об удалении данных агрегаций из БД 

        #region Действия при обнаружении дубликатов в БД (Если уже есть агрегации с указанным кодом и внутренние коды имеют родителя в Честном знаке) 
    
        // Поиск дубликатов в БД 
        if(duplicates.Count > 0)
        {
            // _dialogs.ShowParentCodesAsync 
        }


        //if (duplicates.Count > 0)
        //{
        //    var preview = string.Join(", ", duplicates.Take(5));
        //    if (duplicates.Count > 5) preview += $" и ещё {duplicates.Count - 5}";

        //    _log.Error($"Загрузка отменена: найдены дубликаты кодов ({duplicates.Count}): {preview}");
        //    await _dialogs.ConfirmAsync(
        //        "Дубликаты кодов",
        //        $"Найдены дубликаты кодов ({duplicates.Count}):\n{preview}\n\nЗагрузка отменена, ничего не изменено.",
        //        "Понятно");
        //    return;
        //}
         
        #endregion

        // Опрос HonestSign: у каких кодов есть родительская упаковка

        var allCodes = parsedFiles.SelectMany(f => f.Codes).Distinct().ToList(); 
        IReadOnlyDictionary<string, string>? parents;
         
        try{
            parents = await _honestSign.GetParentCodesAsync(allCodes);
        }
        catch (Exception ex){
            _log.Error($"Не удалось проверить коды в HonestSign: {ex.Message} — загрузка отменена");
            return;
        }

        // null = сервис недоступен: без подтверждения ЧЗ в БД не пишем

        if (parents is null){
            return;
        }

        if (parents.Count > 0)
        {
            var parentCount = parents.Values.Distinct(StringComparer.OrdinalIgnoreCase).Count();
            _log.Warn($"HonestSign: {parents.Count} кодов уже находятся в упаковках ({parentCount} родительских)");

            var proceed = await _dialogs.ShowParentCodesAsync(parents);
            if (!proceed)
            {
                _log.Warn("Загрузка отменена: расформирование не подтверждено");
                return;
            }

            var error = await _honestSign.DisbandAggregationsAsync(
                parents.Values.Distinct(StringComparer.OrdinalIgnoreCase).ToList());

            if (error is not null)
            {
                _log.Error($"Загрузка отменена: расформирование не удалось — {error}");
                await _dialogs.ConfirmAsync(
                    "Расформирование не удалось",
                    $"Не удалось расформировать родительские упаковки:\n{error}\n\nЗагрузка отменена, ничего не изменено.",
                    "Понятно");
                return;
            }

            _log.Info("HonestSign: родительские упаковки расформированы, продолжаю загрузку");
        }
        else{
            _log.Info($"HonestSign: родительских упаковок не найдено ({allCodes.Count} кодов проверено)");
        }

        // Этап 4. Все проверки пройдены: создаём партию и пишем агрегации 
        var firstFileName = parsedFiles[0].FileName;

        Party party;

        try
        {
            party = await _parties.CreatePartyAsync(name.Trim(), firstFileName);
        }
        catch (DbUpdateException ex)
        {
            _log.Error($"Не удалось создать партию: {ex.InnerException?.Message ?? ex.Message}");
            return;
        }
        catch (Exception ex){
            _log.Error($"Не удалось создать партию: {ex.Message}");
            return;
        }

        _log.Info($"Создана партия Id={party.Id} «{party.Name}»");

        int successCount = 0;

        foreach (var (fileName, internalCodes) in parsedFiles)
        {
            try
            {
                var aggregationCode = Path.GetFileNameWithoutExtension(fileName);

                // 1. Проверка структуры кода (DataMatrix / КИТУ) — TODO
                var agg = new Aggregation
                { 
                    Code = aggregationCode,
                    DateTimeCreate = DateTime.Now,
                    // TODO: определение типа по содержимому файла
                    Type = AggregationType.Pallet,
                    Status = AggregationStatus.Complited,
                    PartyId = party.Id.ToString(),   // связь с партией через существующее строковое поле
                    InternalCodes = internalCodes,
                    InternalCodesCount = internalCodes.Count,
                };

                await _databaseService.SaveAsync(agg);

                successCount++;
                _log.Info($"✅ {fileName}: {internalCodes.Count} кодов → партия {party.Id}");
            }
            catch (Exception ex)
            {
                _log.Error($"Ошибка сохранения {fileName}: {ex.Message}");
            }
        }

        // Компенсирующее действие: если ни один файл не сохранился —
        // партия бесполезна, откатываем её создание
        if (successCount == 0)
        {
            _log.Warn("Ни один файл не загружен — откатываю создание партии");
            await _parties.DeletePartyAsync(party.Id);
            await RefreshPartiesAsync();
            return;
        }

        _log.Info($"🎉 Итого загружено: {successCount} из {parsedFiles.Count} → партия {party.Id}");

        SelectedPartyRow = null;
        await RefreshPartiesAsync();
    }


    /// <summary>
    /// Дубликаты: повторы внутри одного файла, между файлами и против кодов,
    /// уже лежащих в БД. Возвращает уникальный набор проблемных кодов.
    /// </summary>
    private async Task<HashSet<string>> FindDuplicatesAsync(
        List<(string FileName, List<string> Codes)> files)
    {

        var comparer = StringComparer.OrdinalIgnoreCase;
        var seen = new HashSet<string>(comparer);
        var duplicates = new HashSet<string>(comparer);

        foreach (var (_, codes) in files)
            foreach (var code in codes)
                if (!seen.Add(code))
                    duplicates.Add(code);

        // Против уже сохранённых агрегаций
        var existing = await _databaseService.GetFilteredAsync(null, null, null);
        var dbCodes  = new HashSet<string>(
            existing.SelectMany(a => a.InternalCodes ?? (IEnumerable<string>)Array.Empty<string>()),
            comparer);

        duplicates.UnionWith(seen.Intersect(dbCodes));
        return duplicates;
    }

    private async Task SendToHonestSignAsync()
    {
        var row = SelectedPartyRow;
        if (row is null || row.Aggregations.Count == 0) return;

        try
        {
            var lines = await _honestSign.SendPartyAsync(row.Party, row.Aggregations);
            foreach (var line in lines)
                _log.Info(line);

            _log.Info($"Партия {row.Id}: отправлено в HonestSign {lines.Count} агрегаций");
            RefreshPartyDetails();
        }
        catch (Exception ex)
        {
            _log.Error($"Ошибка отправки в HonestSign: {ex.Message}");
        }
    }


    private void RefreshPartyDetails()
    {

        var row = SelectedPartyRow;

        PartyTypeStats.Clear();
        SentJournal.Clear();

        if (row is null) return;

        // Состав по типам: нулевые не показываем
        foreach (var group in row.Aggregations
                     .GroupBy(a => a.Type)
                     .Where(g => g.Count() > 0)
                     .OrderBy(g => (short)g.Key))
        {
            PartyTypeStats.Add(new TypeStatItem
            {
                TypeName = TypeMappings.MapTypeName(group.Key),
                Count = group.Count()
            });
        }

        // Журнал отправок по этой партии
        foreach (var entry in _honestSign.GetJournal(row.Party.Id.ToString()))
            SentJournal.Add(entry);
    }
}

/// <summary>
/// Строка таблицы партий 
/// </summary>
public class PartyRow
{
    public Party Party { get; }
    public long Id { get; }
    public string Name { get; }
    public DateTime DateCreate { get; }
    public string CreatedText => DateCreate.ToString("dd.MM.yyyy HH:mm");
    public int AggregationsCount { get; }
    public int CodesCount { get; }
    public bool HasAggregations => AggregationsCount > 0;
    public string Subtitle =>
        $"Id {Id} · {CreatedText} · {AggregationsCount} агрегаций · {CodesCount} кодов";

    public IReadOnlyList<Aggregation> Aggregations { get; }

    public PartyRow(Party party, IReadOnlyList<Aggregation> aggregations)
    {
        Party = party;
        Id = party.Id;
        Name = party.Name;
        DateCreate = party.DateCreate;
        Aggregations = aggregations;
        AggregationsCount = aggregations.Count;
        CodesCount = aggregations.Sum(a => a.InternalCodes.Count);
    }
}

public class TypeStatItem
{
    public string TypeName { get; set; } = string.Empty;
    public int Count { get; set; }
}
