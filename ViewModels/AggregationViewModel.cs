
#region Без камеры 

//using IKAMark.Utils.Aggregations.Services;
//using IKAMark.Utils.Aggregations.Models;
//using System.Collections.ObjectModel;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Avalonia.Threading;
//using Avalonia.Controls;
//using System.Reactive;
//using System.Linq;
//using ReactiveUI;
//using System;


//namespace IKAMark.Utils.Aggregations.ViewModels;


//// Встроить функционал агрегирования с помощью камеры тех-зрения 
//// Важно! Отрефачить код - разбить на более мелкие составляющие 


//public enum AggregationMode { Select, Scanner, Camera }
//public enum ScanAction { Add, Remove }


//public class AggregationViewModel : ViewModelBase
//{

//    public AggregationViewModel(IAggregationService agg, IDeviceService devices, ILogService log, INavigationService navigation,
//        ICodeImageGenerator codeImageGenerator) : base(navigation)
//    {
//        _agg = agg;
//        _devices = devices;
//        _log = log;
//        _codeImageGenerator = codeImageGenerator;

//        OpenScannerCommand = ReactiveCommand.Create(() => { Mode = AggregationMode.Scanner; SetStatus("", true); });
//        OpenCameraCommand = ReactiveCommand.Create(() => { Mode = AggregationMode.Camera; });
//        BackToSelectCommand = ReactiveCommand.Create(() => { ExitView(); IsWaitingForConfirm = false; Mode = AggregationMode.Select; });

//        CreatePartyCommand = ReactiveCommand.CreateFromTask(CreatePartyAsync);
//        ContinueSelectedCommand = ReactiveCommand.CreateFromTask(ContinueSelectedAsync);
//        PauseCommand = ReactiveCommand.CreateFromTask(PauseAsync);
//        CloseCommand = ReactiveCommand.CreateFromTask(CloseAsync, this.WhenAnyValue(x => x.CanClose));
//        ExitViewCommand = ReactiveCommand.Create(ExitView);
//        ClearConsoleCommand = ReactiveCommand.Create(() => { _log.Logs.Clear(); });

//        SetKiguCommand = ReactiveCommand.Create(() => { CisesType = "КИГУ"; });
//        SetKinCommand = ReactiveCommand.Create(() => { CisesType = "КИН"; });
//        SetKituCommand = ReactiveCommand.Create(() => { CisesType = "КИТУ"; });

//        RePrintCommand = ReactiveCommand.CreateFromTask(RePrintBoxCodeAsync);

//        _agg.PropertyChanged += (_, _) => Dispatcher.UIThread.Post(async () => await SyncAllAsync());
//        _devices.PropertyChanged += (_, e) =>
//        {
//            if (e.PropertyName == nameof(IDeviceService.ActiveScannerConfigId))
//                this.RaisePropertyChanged(nameof(ScannerStatus));
//        };

//        _devices.Scanned += (code, type, func) =>
//        {
//            if (!IsScannerMode) return;
//            if (IsViewMode) return;
//            _ = Dispatcher.UIThread.InvokeAsync(async () => await OnScanAsync(code));
//        };
//    }

//    private readonly IAggregationService _agg;
//    private readonly IDeviceService _devices;
//    private readonly ILogService _log;
//    private readonly ICodeImageGenerator _codeImageGenerator;


//    public ObservableCollection<PartyRow> Parties { get; } = new();
//    public ObservableCollection<string> ScannedCodes { get; } = new();
//    public ObservableCollection<string> ClosedPartyCodes { get; } = new();
//    public ObservableCollection<string> Logs => _log.Logs;

//    public bool IsStatusVisible => HasStatus && !IsWaitingForConfirm;


//    // Bool-обёртки для AggregationType (чтобы не тащить enum в XAML)
//    public bool IsBoxSelected
//    {
//        get => SelectedAggType == AggregationType.Box;
//        set
//        {
//            if (value && SelectedAggType != AggregationType.Box)
//            {
//                SelectedAggType = AggregationType.Box;
//                this.RaisePropertyChanged(nameof(IsBoxSelected));
//                this.RaisePropertyChanged(nameof(IsPalletSelected));
//            }
//        }
//    }

//    public bool IsPalletSelected
//    {
//        get => SelectedAggType == AggregationType.Pallet;
//        set
//        {
//            if (value && SelectedAggType != AggregationType.Pallet)
//            {
//                SelectedAggType = AggregationType.Pallet;
//                this.RaisePropertyChanged(nameof(IsBoxSelected));
//                this.RaisePropertyChanged(nameof(IsPalletSelected));
//            }
//        }
//    }

//    // Bool-обёртки для ScanAction
//    public bool IsAddMode
//    {
//        get => ScanMode == ScanAction.Add;
//        set
//        {
//            if (value && ScanMode != ScanAction.Add)
//            {
//                ScanMode = ScanAction.Add;
//                this.RaisePropertyChanged(nameof(IsAddMode));
//                this.RaisePropertyChanged(nameof(IsRemoveMode));
//            }
//        }
//    }

//    public bool IsRemoveMode
//    {
//        get => ScanMode == ScanAction.Remove;
//        set
//        {
//            if (value && ScanMode != ScanAction.Remove)
//            {
//                ScanMode = ScanAction.Remove;
//                this.RaisePropertyChanged(nameof(IsAddMode));
//                this.RaisePropertyChanged(nameof(IsRemoveMode));
//            }
//        }
//    }

//    // Ширина колонки панели партий: есть только в режиме сканера
//    public GridLength LeftColumn => IsScannerMode ? new GridLength(380) : new GridLength(0);

//    // Высота строки консоли: есть только в режиме сканера
//    public GridLength ConsoleRow => IsScannerMode ? new GridLength(200) : new GridLength(0);


//    // Режим экрана
//    private AggregationMode _mode = AggregationMode.Select;
//    public AggregationMode Mode
//    {
//        get => _mode;
//        set
//        {
//            this.RaiseAndSetIfChanged(ref _mode, value);
//            this.RaisePropertyChanged(nameof(IsSelectMode));
//            this.RaisePropertyChanged(nameof(IsScannerMode));
//            this.RaisePropertyChanged(nameof(IsCameraMode));
//            this.RaisePropertyChanged(nameof(ConsoleRow));
//            this.RaisePropertyChanged(nameof(LeftColumn));
//        }
//    }

//    public bool IsSelectMode => Mode == AggregationMode.Select;
//    public bool IsScannerMode => Mode == AggregationMode.Scanner;
//    public bool IsCameraMode => Mode == AggregationMode.Camera;

//    // Просмотр закрытой партии
//    private bool _isViewMode;
//    public bool IsViewMode
//    {
//        get => _isViewMode;
//        set
//        {
//            this.RaiseAndSetIfChanged(ref _isViewMode, value);
//            this.RaisePropertyChanged(nameof(IsIdleHint));
//        }
//    }

//    public bool IsIdleHint => !IsAggregationActive && !IsViewMode && !IsWaitingForConfirm;

//    private string _viewPartyName = "";
//    public string ViewPartyName { get => _viewPartyName; set => this.RaiseAndSetIfChanged(ref _viewPartyName, value); }

//    private string _closedAggregationInfo = "";
//    public string ClosedAggregationInfo { get => _closedAggregationInfo; set => this.RaiseAndSetIfChanged(ref _closedAggregationInfo, value); }

//    // ── Партия ──
//    private PartyRow? _selectedParty;
//    public PartyRow? SelectedParty
//    {
//        get => _selectedParty;
//        set
//        {
//            this.RaiseAndSetIfChanged(ref _selectedParty, value);
//            if (!IsAggregationActive && IsViewMode) ExitView();
//        }
//    }


//    private string _newPartyName = "";
//    public string NewPartyName { get => _newPartyName; set => this.RaiseAndSetIfChanged(ref _newPartyName, value); }

//    private string _newPartyGtin = "";
//    public string NewPartyGtin { get => _newPartyGtin; set => this.RaiseAndSetIfChanged(ref _newPartyGtin, value); }

//    // ── Тип агрегации ──
//    private string _cisesType = "КИТУ";
//    public string CisesType
//    {
//        get => _cisesType;
//        set
//        {
//            this.RaiseAndSetIfChanged(ref _cisesType, value);
//            this.RaisePropertyChanged(nameof(IsKigu));
//            this.RaisePropertyChanged(nameof(IsKin));
//            this.RaisePropertyChanged(nameof(IsKitu));
//            this.RaisePropertyChanged(nameof(IsGtinRequired));
//            this.RaisePropertyChanged(nameof(GtinHint));
//        }
//    }

//    public bool IsKigu => CisesType == "КИГУ";
//    public bool IsKin => CisesType == "КИН";
//    public bool IsKitu => CisesType == "КИТУ";
//    public bool IsGtinRequired => !IsKitu;
//    public string GtinHint => IsKigu ? "GTIN групповой упаковки" : IsKin ? "GTIN кода набора" : "GTIN не требуется — пропишется нулями";

//    // ── Настройки ──
//    private AggregationType _selectedAggType = AggregationType.Box;
//    public AggregationType SelectedAggType { get => _selectedAggType; set => this.RaiseAndSetIfChanged(ref _selectedAggType, value); }

//    private ScanAction _scanMode = ScanAction.Add;
//    public ScanAction ScanMode { get => _scanMode; set => this.RaiseAndSetIfChanged(ref _scanMode, value); }

//    // ── Состояние агрегации ──
//    public bool IsAggregationActive => _agg.IsAggregationActive;
//    public string CurrentPartyName => _agg.CurrentPartyName ?? "Партия не выбрана";
//    public int ScannedCount => _agg.ScannedCount;
//    public string CounterText => $"{_agg.ScannedCount} / {_agg.MaxCodes}";
//    public bool CanClose => IsAggregationActive && _agg.ScannedCount == _agg.MaxCodes;

//    public string ScannerStatus => _devices.ActiveScanner is not null ? "Сканер подключен" : "Сканер не подключен — зайдите в «Устройства»";

//    public int MaxCodes
//    {
//        get => _agg.MaxCodes;
//        set
//        {
//            if (value < 1) value = 1;
//            _agg.MaxCodes = value;
//            this.RaisePropertyChanged(nameof(MaxCodes));
//            this.RaisePropertyChanged(nameof(CounterText));
//            this.RaisePropertyChanged(nameof(CanClose));
//        }
//    }

//    // ── Ожидание закрытия ──
//    private bool _isWaitingForConfirm;
//    public bool IsWaitingForConfirm
//    {
//        get => _isWaitingForConfirm;
//        set
//        {
//            this.RaiseAndSetIfChanged(ref _isWaitingForConfirm, value);
//            this.RaisePropertyChanged(nameof(IsIdleHint));
//            this.RaisePropertyChanged(nameof(IsStatusVisible));
//        }
//    }

//    private string _generatedBoxCode = "";
//    public string GeneratedBoxCode { get => _generatedBoxCode; set => this.RaiseAndSetIfChanged(ref _generatedBoxCode, value); }

//    // Статус
//    public string StatusText { get; private set; } = "";
//    public bool HasStatus => StatusText.Length > 0;
//    public string StatusBackground => _lastAccepted ? "#F0FDF4" : "#FEF2F2";
//    public string StatusForeground => _lastAccepted ? "#166534" : "#B91C1C";
//    private bool _lastAccepted = true;

//    // Дебаунс сканера: одно считывание приходит двумя событиями подряд
//    private string? _lastScanCode;
//    private DateTime _lastScanTime;

//    // Команды
//    public ReactiveCommand<Unit, Unit> OpenScannerCommand { get; }
//    public ReactiveCommand<Unit, Unit> OpenCameraCommand { get; }
//    public ReactiveCommand<Unit, Unit> BackToSelectCommand { get; }
//    public ReactiveCommand<Unit, Unit> CreatePartyCommand { get; }
//    public ReactiveCommand<Unit, Unit> ContinueSelectedCommand { get; }
//    public ReactiveCommand<Unit, Unit> PauseCommand { get; }
//    public ReactiveCommand<Unit, Unit> CloseCommand { get; }
//    public ReactiveCommand<Unit, Unit> ExitViewCommand { get; }
//    public ReactiveCommand<Unit, Unit> ClearConsoleCommand { get; }
//    public ReactiveCommand<Unit, Unit> SetKiguCommand { get; }
//    public ReactiveCommand<Unit, Unit> SetKinCommand { get; }
//    public ReactiveCommand<Unit, Unit> SetKituCommand { get; }
//    public ReactiveCommand<Unit, Unit> RePrintCommand { get; }


//    private async Task RePrintBoxCodeAsync()
//    {
//        if (string.IsNullOrEmpty(GeneratedBoxCode)) return;
//        try
//        {
//            await _devices.Printers.PrintLabelAsync(GeneratedBoxCode, "Короб", DateTime.Now.ToString("dd.MM.yyyy"));
//            SetStatus("Код отправлен на перепечатку", true);
//        }
//        catch (Exception ex) { SetStatus($"Ошибка печати: {ex.Message}", false); }
//    }

//    public async Task LoadAsync()
//    {
//        await _agg.LoadAsync();
//        Dispatcher.UIThread.Post(async () => await SyncAllAsync());

//        if (_agg.IsAggregationActive)
//        {
//            Mode = AggregationMode.Scanner;
//            SetStatus($"Продолжаем агрегацию партии «{CurrentPartyName}»", true);
//        }
//    }

//    private async Task SyncAllAsync()
//    {
//        await SyncPartiesAsync();
//        SyncScanned();
//        RefreshDependent();
//    }

//    private bool _syncingParties;

//    private async Task SyncPartiesAsync()
//    {
//        if (_syncingParties) return;
//        _syncingParties = true;
//        try
//        {
//            // сохраняем Id выделенной партии — по нему восстановим выделение после пересборки
//            var selectedId = SelectedParty?.Party.Id;

//            var rows = new List<PartyRow>();
//            foreach (var p in _agg.Parties)
//            {
//                var aggregations = await _agg.GetClosedAggregationsAsync(p.Id.ToString());
//                rows.Add(new PartyRow(p, aggregations));
//            }

//            Parties.Clear();
//            foreach (var r in rows) Parties.Add(r);

//            // восстановление выделения: по Id, а если не нашлось — по активной партии сервиса
//            SelectedParty = Parties.FirstOrDefault(r => r.Party.Id == selectedId)
//                            ?? Parties.FirstOrDefault(r => _agg.IsAggregationActive && r.Party.Name == _agg.CurrentPartyName);

//            this.RaisePropertyChanged(nameof(Parties));
//        }
//        finally
//        {
//            _syncingParties = false;
//        }
//    }


//    private void SyncScanned()
//    {
//        ScannedCodes.Clear();
//        foreach (var code in _agg.ScannedCodes) ScannedCodes.Add(code);
//        this.RaisePropertyChanged(nameof(ScannedCodes));
//    }

//    private void RefreshDependent()
//    {
//        this.RaisePropertyChanged(nameof(IsAggregationActive));
//        this.RaisePropertyChanged(nameof(CurrentPartyName));
//        this.RaisePropertyChanged(nameof(ScannedCount));
//        this.RaisePropertyChanged(nameof(CounterText));
//        this.RaisePropertyChanged(nameof(CanClose));
//        this.RaisePropertyChanged(nameof(IsIdleHint));
//    }

//    private async Task CreatePartyAsync()
//    {
//        var name = NewPartyName.Trim();
//        if (name.Length == 0) { SetStatus("Введите название партии", false); return; }
//        if (IsAggregationActive) { SetStatus("Сначала закройте текущую агрегацию", false); return; }

//        var gtin = NewPartyGtin.Trim();
//        if (IsGtinRequired && gtin.Length == 0) { SetStatus($"Введите {GtinHint}", false); return; }

//        ExitView();
//        IsWaitingForConfirm = false;

//        var party = await _agg.CreatePartyAsync(name, CisesType, gtin);
//        NewPartyName = ""; NewPartyGtin = "";

//        if (party is null) { SetStatus("Не удалось создать партию — смотрите консоль", false); return; }

//        await SyncPartiesAsync();
//        await _agg.SelectPartyAsync(party);
//        Dispatcher.UIThread.Post(async () => await SyncAllAsync());

//        Mode = AggregationMode.Scanner;
//        SetStatus($"Партия «{party.Name}» ({CisesType}) создана — сканируйте коды", true);
//    }

//    private async Task ContinueSelectedAsync()
//    {
//        if (IsAggregationActive) { SetStatus("Сначала закройте текущую агрегацию", false); return; }
//        if (SelectedParty is null) { SetStatus("Выберите партию в списке", false); return; }

//        var party = SelectedParty.Party;
//        var result = await _agg.SelectPartyAsync(party);

//        switch (result)
//        {
//            case PartySelectResult.ClosedView:
//                await EnterViewModeAsync(party);
//                break;
//            case PartySelectResult.Busy:
//                SetStatus("Агрегация уже активна в другой партии", false);
//                break;
//            default:
//                ExitView();
//                IsWaitingForConfirm = false;
//                await SyncAllAsync();
//                Mode = AggregationMode.Scanner;
//                SetStatus($"Партия «{CurrentPartyName}» — сканируйте коды", true);
//                break;
//        }
//    }

//    private async Task EnterViewModeAsync(Party party)
//    {
//        var closed = await _agg.GetLastClosedAggregationAsync(party.Id.ToString());
//        if (closed is null) { SetStatus("Закрытый короб не найден", false); return; }

//        ClosedPartyCodes.Clear();
//        foreach (var code in closed.InternalCodes ?? new List<string>()) ClosedPartyCodes.Add(code);

//        ViewPartyName = party.Name;
//        ClosedAggregationInfo = $"Код короба (SSCC): {closed.Code}\nКодов в коробе: {closed.InternalCodesCount}\nДата закрытия: {closed.DateTimeCreate:dd.MM.yyyy HH:mm:ss}";

//        IsViewMode = true;
//        Mode = AggregationMode.Scanner;
//        await SyncAllAsync();
//        SetStatus($"Партия «{party.Name}» закрыта — только просмотр, сканирование недоступно", true);
//    }

//    private void ExitView()
//    {
//        if (!IsViewMode) return;
//        IsViewMode = false;
//        ViewPartyName = "";
//        ClosedAggregationInfo = "";
//        ClosedPartyCodes.Clear();
//    }

//    private async Task PauseAsync()
//    {
//        await _agg.PauseCurrentAsync();
//        await SyncAllAsync();
//        IsWaitingForConfirm = false;
//        Mode = AggregationMode.Select;
//        SetStatus("Агрегация приостановлена", true);
//    }

//    private Avalonia.Media.Imaging.Bitmap _codeImage;
//    public Avalonia.Media.Imaging.Bitmap CodeImage
//    {
//        get => _codeImage;
//        set => this.RaiseAndSetIfChanged(ref _codeImage, value);
//    }

//    private async Task CloseAsync()
//    {
//        if (!IsWaitingForConfirm) await StartClosingSequenceAsync();
//    }

//    // ═══════════════════════════════════════════════════════════
//    // ЛОГИКА СКАНИРОВАНИЯ
//    // ═══════════════════════════════════════════════════════════
//    private async Task OnScanAsync(string code)
//    {
//        if (string.IsNullOrWhiteSpace(code)) return;
//        if (IsViewMode) return;

//        // Дебаунс: сканер шлёт одно считывание двумя событиями подряд
//        if (code == _lastScanCode && (DateTime.Now - _lastScanTime).TotalMilliseconds < 800)
//            return;
//        _lastScanCode = code;
//        _lastScanTime = DateTime.Now;

//        // 1. Если мы ждем подтверждения закрытия
//        if (IsWaitingForConfirm)
//        {
//            if (code == GeneratedBoxCode)
//            {
//                var result = await _agg.CloseCurrentAsync();
//                await SyncAllAsync();

//                IsWaitingForConfirm = false;
//                GeneratedBoxCode = "";

//                // остаёмся в режиме сканера той же партии, счётчик — 0/N
//                Mode = AggregationMode.Scanner;
//                SetStatus($"Короб закрыт ({result.Sscc}) — агрегируйте следующий короб", true);
//            }
//            else
//            {
//                SetStatus("ОШИБКА: Отсканирован не тот код! Ожидается код закрытия короба.", false);
//            }
//            return;
//        }

//        // 2. Обычный процесс (Добавление/Удаление)
//        if (ScanMode == ScanAction.Add)
//        {   
//            // В короб нельзя добавлять коды коробов (КИТУ/SSCC) — только коды товара
//            if (SelectedAggType == AggregationType.Box && await IsSsccLikeCode(code))
//            {
//                SetStatus("Это код короба (КИТУ), а не код товара — в короб его добавить нельзя", false);
//                return;
//            }

//            var result = await _agg.HandleScanAsync(code);
//            SyncScanned();
//            RefreshDependent();
//            SetStatus(result.Message, result.Accepted);

//            // 3. Если достигли лимита -> Запускаем печать
//            if (CanClose && !IsWaitingForConfirm)
//                await StartClosingSequenceAsync();



//        }
//        else
//        {
//            var result = await _agg.RemoveCodeAsync(code);
//            SyncScanned();
//            RefreshDependent();
//            SetStatus(result.Message, result.Accepted);
//        }
//    }


//    // SSCC-подобный код: чистые 18 цифр или AI(00) + 18 цифр.
//    // КИ DataMatrix содержит разделитель групп GS (0x1D) — значит, это не SSCC
//    private async Task<bool> IsSsccLikeCode(string code)
//    {

//        if (code.Contains('')) return false;

//        var digits = new string(code.Where(char.IsDigit).ToArray());
//        if (digits.Length  < 18) return false;                              // голый SSCC

//        if (digits.StartsWith("00"))
//        { 
//            var sscc = await _agg.GetSSCCByCodeAsync(code); 
//            return sscc != null;
//        } // SSCC с AI(00)
//        return false;
//    }


//    private async Task StartClosingSequenceAsync()
//    {
//        try
//        {
//            // Id выделенной партии, а если выделение потерялось — активной партии сервиса
//            var partyId = SelectedParty?.Party.Id.ToString()
//                          ?? _agg.CurrentPartyId?.ToString();

//            if (partyId is null)
//            {
//                SetStatus("Партия не определена — выберите её в списке", false);
//                return;
//            }

//            switch (SelectedAggType)
//            {
//                case AggregationType.Set:
//                    SetStatus("ПОКА НЕ РЕАЛИЗОВАНО", false);
//                    return;

//                case AggregationType.Group:
//                    SetStatus("ПОКА НЕ РЕАЛИЗОВАНО", false);
//                    return;

//                case AggregationType.Box:
//                    {
//                        var code = await _agg.GetFreeSSCCAndSetToParty(SelectedAggType, partyId);
//                        if (code is null)
//                        {
//                            SetStatus("ВНИМАНИЕ: Нет свободного кода КИТУ (КОРОБ)! Код не напечатан.", false);
//                            return;
//                        }

//                        var isGenerated = await _codeImageGenerator.GenerateCodeImage(CodeType.SSCC, code);
//                        if (!isGenerated) _log.Error("Ошибка генерации изображения кода");
//                        else CodeImage = new("sscc.png");

//                        await _devices.Printers.PrintLabelAsync(code);
//                        SetStatus("Короб собран. Код отправлен на принтер. Отсканируйте его для подтверждения!", true);
//                        GeneratedBoxCode = code;
//                        IsWaitingForConfirm = true;
//                        return;
//                    }

//                case AggregationType.Pallet:
//                    {
//                        var code = await _agg.GetFreeSSCCAndSetToParty(SelectedAggType, partyId);
//                        if (code is null)
//                        {
//                            SetStatus("ВНИМАНИЕ: Нет свободного кода КИТУ (ПАЛЛЕТ)! Код не напечатан.", false);
//                            return;
//                        }

//                        var isGenerated = await _codeImageGenerator.GenerateCodeImage(CodeType.SSCC, code);
//                        if (!isGenerated) _log.Error("Ошибка генерации изображения кода");
//                        else CodeImage = new("sscc.png"); // Пока хардкод

//                        await _devices.Printers.PrintLabelAsync(code);
//                        SetStatus("Паллет собран. Код отправлен на принтер. Отсканируйте его для подтверждения!", true);
//                        GeneratedBoxCode = code;
//                        IsWaitingForConfirm = true;
//                        return;
//                    }
//            }
//        }
//        catch (Exception ex)
//        {
//            SetStatus($"Ошибка печати: {ex.Message}", false);
//        }
//    }

//    private void SetStatus(string text, bool accepted)
//    {
//        StatusText = text;
//        _lastAccepted = accepted;
//        this.RaisePropertyChanged(nameof(StatusText));
//        this.RaisePropertyChanged(nameof(HasStatus));
//        this.RaisePropertyChanged(nameof(IsStatusVisible));
//        this.RaisePropertyChanged(nameof(StatusBackground));
//        this.RaisePropertyChanged(nameof(StatusForeground));
//    }
//} 
#endregion
 
using IKAMark.Utils.Aggregations.Services;
using IKAMark.Utils.Aggregations.Models;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Threading;
using Avalonia.Controls;
using System.Reactive;
using System.Linq;
using ReactiveUI;
using System;


namespace IKAMark.Utils.Aggregations.ViewModels;


public enum AggregationMode { Select, Scanner, Camera }
public enum ScanAction { Add, Remove }
 

public class AggregationViewModel : ViewModelBase
{

    public AggregationViewModel(IAggregationService agg, IDeviceService devices, ILogService log, INavigationService navigation,
        ICodeImageGenerator codeImageGenerator) : base(navigation)
    {
        _agg = agg;
        _devices = devices;
        _log = log;
        _codeImageGenerator = codeImageGenerator;

        OpenScannerCommand  = ReactiveCommand.Create(() => { Mode = AggregationMode.Scanner; IsVisibleCamera = true; SetStatus("", true); });
        OpenCameraCommand   = ReactiveCommand.Create(() => { Mode = AggregationMode.Camera;  IsVisibleCamera = true; });
        BackToSelectCommand = ReactiveCommand.Create(() => { ExitView(); IsWaitingForConfirm = false; Mode = AggregationMode.Select; });

        CreatePartyCommand      = ReactiveCommand.CreateFromTask(CreatePartyAsync);
        ContinueSelectedCommand = ReactiveCommand.CreateFromTask(ContinueSelectedAsync);
        PauseCommand            = ReactiveCommand.CreateFromTask(PauseAsync);
        CloseCommand            = ReactiveCommand.CreateFromTask(CloseAsync, this.WhenAnyValue(x => x.CanClose));
        ExitViewCommand         = ReactiveCommand.Create(ExitView);
        ClearConsoleCommand     = ReactiveCommand.Create(() => { _log.Logs.Clear(); });

        SetKiguCommand = ReactiveCommand.Create(() => { CisesType = "КИГУ"; });
        SetKinCommand  = ReactiveCommand.Create(() => { CisesType = "КИН"; });
        SetKituCommand = ReactiveCommand.Create(() => { CisesType = "КИТУ"; });

        RePrintCommand = ReactiveCommand.CreateFromTask(RePrintBoxCodeAsync);

        _agg.PropertyChanged += (_, _) => Dispatcher.UIThread.Post(async () => await SyncAllAsync());
        _devices.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(IDeviceService.ActiveScannerConfigId))
                this.RaisePropertyChanged(nameof(ScannerStatus));
        };

        _devices.Scanned += (code, type, func) =>
        {
            if (!IsDeviceMode) return;
            if (IsViewMode) return;
            _ = Dispatcher.UIThread.InvokeAsync(async () => await OnScanAsync(code));
        };
    }

    private readonly IAggregationService _agg;
    private readonly IDeviceService _devices;
    private readonly ILogService _log;
    private readonly ICodeImageGenerator _codeImageGenerator;

    public ObservableCollection<PartyRow> Parties { get; } = new();
    public ObservableCollection<string> ScannedCodes { get; } = new();
    public ObservableCollection<string> ClosedPartyCodes { get; } = new();
    public ObservableCollection<string> Logs => _log.Logs;

    public bool IsStatusVisible => HasStatus && !IsWaitingForConfirm;
     
    private bool _isVisibleCamera;
    public bool IsVisibleCamera
    {
        get => _isVisibleCamera;
        set => this.RaiseAndSetIfChanged(ref _isVisibleCamera, value);
    }
     
    // Bool-обёртки для AggregationType (чтобы не тащить enum в XAML)
    public bool IsBoxSelected
    {
        get => SelectedAggType == AggregationType.Box;
        set
        {
            if (value && SelectedAggType != AggregationType.Box)
            {
                SelectedAggType = AggregationType.Box;
                this.RaisePropertyChanged(nameof(IsBoxSelected));
                this.RaisePropertyChanged(nameof(IsPalletSelected));
            }
        }
    }

    public bool IsPalletSelected
    {
        get => SelectedAggType == AggregationType.Pallet;
        set
        {
            if (value && SelectedAggType != AggregationType.Pallet)
            {
                SelectedAggType = AggregationType.Pallet;
                this.RaisePropertyChanged(nameof(IsBoxSelected));
                this.RaisePropertyChanged(nameof(IsPalletSelected));
            }
        }
    }

    // Bool-обёртки для ScanAction
    public bool IsAddMode
    {
        get => ScanMode == ScanAction.Add;
        set
        {
            if (value && ScanMode != ScanAction.Add)
            {
                ScanMode = ScanAction.Add;
                this.RaisePropertyChanged(nameof(IsAddMode));
                this.RaisePropertyChanged(nameof(IsRemoveMode));
            }
        }
    }

    public bool IsRemoveMode
    {
        get => ScanMode == ScanAction.Remove;
        set
        {
            if (value && ScanMode != ScanAction.Remove)
            {
                ScanMode = ScanAction.Remove;
                this.RaisePropertyChanged(nameof(IsAddMode));
                this.RaisePropertyChanged(nameof(IsRemoveMode));
            }
        }
    }

    // Ширина колонки панели партий: есть в режимах сканера и камеры
    public GridLength LeftColumn => IsDeviceMode ? new GridLength(380) : new GridLength(0);

    // Высота строки консоли: есть в режимах сканера и камеры
    public GridLength ConsoleRow => IsDeviceMode ? new GridLength(200) : new GridLength(0);

    // Режим экрана
    private AggregationMode _mode = AggregationMode.Select;
    public AggregationMode Mode
    {
        get => _mode;
        set{
            this.RaiseAndSetIfChanged(ref _mode, value);
            this.RaisePropertyChanged(nameof(IsSelectMode));
            this.RaisePropertyChanged(nameof(IsScannerMode));
            this.RaisePropertyChanged(nameof(IsCameraMode));
            this.RaisePropertyChanged(nameof(IsDeviceMode));
            this.RaisePropertyChanged(nameof(ConsoleRow));
            this.RaisePropertyChanged(nameof(LeftColumn));
        }
    }

    public bool IsSelectMode => Mode == AggregationMode.Select;
    public bool IsScannerMode => Mode == AggregationMode.Scanner;
    public bool IsCameraMode => Mode == AggregationMode.Camera;
    public bool IsDeviceMode => IsScannerMode || IsCameraMode;

    public string CameraStatus => "Камера не подключена — изображение появится после интеграции";

    // Просмотр закрытой партии
    private bool _isViewMode;
    public bool IsViewMode
    {
        get => _isViewMode;
        set
        {
            this.RaiseAndSetIfChanged(ref _isViewMode, value);
            this.RaisePropertyChanged(nameof(IsIdleHint));
        }
    }

    public bool IsIdleHint => !IsAggregationActive && !IsViewMode && !IsWaitingForConfirm;

    private string _viewPartyName         = "";
    public string ViewPartyName { get => _viewPartyName; set => this.RaiseAndSetIfChanged(ref _viewPartyName, value); }

    private string _closedAggregationInfo = "";
    public string ClosedAggregationInfo { get => _closedAggregationInfo; set => this.RaiseAndSetIfChanged(ref _closedAggregationInfo, value); }

    // Партия  
    private PartyRow? _selectedParty;
    public PartyRow? SelectedParty
    {
        get => _selectedParty;
        set
        {
            this.RaiseAndSetIfChanged(ref _selectedParty, value);
            if (!IsAggregationActive && IsViewMode) ExitView();
        }
    }

    private string _newPartyName = "";
    public string NewPartyName { get => _newPartyName; set => this.RaiseAndSetIfChanged(ref _newPartyName, value); }

    private string _newPartyGtin = "";
    public string NewPartyGtin { get => _newPartyGtin; set => this.RaiseAndSetIfChanged(ref _newPartyGtin, value); }

    // Тип агрегации 
    private string _cisesType = "КИТУ";
    public string CisesType
    {
        get => _cisesType;
        set
        {
            this.RaiseAndSetIfChanged(ref _cisesType, value);
            this.RaisePropertyChanged(nameof(IsKigu));
            this.RaisePropertyChanged(nameof(IsKin));
            this.RaisePropertyChanged(nameof(IsKitu));
            this.RaisePropertyChanged(nameof(IsGtinRequired));
            this.RaisePropertyChanged(nameof(GtinHint));
        }
    }

    public bool IsKigu => CisesType == "КИГУ";
    public bool IsKin => CisesType == "КИН";
    public bool IsKitu => CisesType == "КИТУ";
    public bool IsGtinRequired => !IsKitu;
    public string GtinHint => IsKigu ? "GTIN групповой упаковки" : IsKin ? "GTIN кода набора" : "GTIN не требуется — пропишется нулями";

    // Настройки 
    private AggregationType _selectedAggType = AggregationType.Box;
    public AggregationType SelectedAggType { get => _selectedAggType; set => this.RaiseAndSetIfChanged(ref _selectedAggType, value); }

    private ScanAction _scanMode = ScanAction.Add;
    public ScanAction ScanMode { get => _scanMode; set => this.RaiseAndSetIfChanged(ref _scanMode, value); }

    // Состояние агрегации 
    public bool IsAggregationActive => _agg.IsAggregationActive;
    public string CurrentPartyName => _agg.CurrentPartyName ?? "Партия не выбрана";
    public int ScannedCount => _agg.ScannedCount;
    public string CounterText => $"{_agg.ScannedCount} / {_agg.MaxCodes}";
    public bool CanClose => IsAggregationActive && _agg.ScannedCount == _agg.MaxCodes;

    public string ScannerStatus => _devices.ActiveScanner is not null ? "Сканер подключен" : "Сканер не подключен — зайдите в «Устройства»";

    public int MaxCodes
    {
        get => _agg.MaxCodes;
        set
        {
            if (value < 1) value = 1;
            _agg.MaxCodes = value;
            this.RaisePropertyChanged(nameof(MaxCodes));
            this.RaisePropertyChanged(nameof(CounterText));
            this.RaisePropertyChanged(nameof(CanClose));
        }
    }
     
    private int _codesInRawCount;

    /// <summary>
    /// Максимальне 
    /// </summary>
    public int CodesInRawCount
    {
        get => _codesInRawCount;
        set => this.RaiseAndSetIfChanged(ref _codesInRawCount, value);
    }

    // Ожидание закрытия 
    private bool _isWaitingForConfirm;
    public bool IsWaitingForConfirm
    {
        get => _isWaitingForConfirm;
        set
        {
            this.RaiseAndSetIfChanged(ref _isWaitingForConfirm, value);
            this.RaisePropertyChanged(nameof(IsIdleHint));
            this.RaisePropertyChanged(nameof(IsStatusVisible));
        }
    }


    private string _generatedBoxCode = "";
    public string GeneratedBoxCode { get => _generatedBoxCode; set => this.RaiseAndSetIfChanged(ref _generatedBoxCode, value); }

    // ── Камера: кадр видео и флаг заглушки ──
    private Avalonia.Media.Imaging.Bitmap? _cameraImage;
    public Avalonia.Media.Imaging.Bitmap? CameraImage
    {
        get => _cameraImage;
        set
        {
            this.RaiseAndSetIfChanged(ref _cameraImage, value);
            this.RaisePropertyChanged(nameof(HasCameraImage));
            this.RaisePropertyChanged(nameof(IsCameraPlaceholder));
        }
    }

    public bool HasCameraImage => CameraImage is not null;
    public bool IsCameraPlaceholder => !HasCameraImage;

    // Статус
    public string StatusText { get; private set; } = "";
    public bool HasStatus => StatusText.Length > 0;
    public string StatusBackground => _lastAccepted ? "#F0FDF4" : "#FEF2F2";
    public string StatusForeground => _lastAccepted ? "#166534" : "#B91C1C";
    private bool _lastAccepted = true;

    // Дебаунс сканера: одно считывание приходит двумя событиями подряд
    private string? _lastScanCode;
    private DateTime _lastScanTime;

    // Команды
    public ReactiveCommand<Unit, Unit> OpenScannerCommand { get; }
    public ReactiveCommand<Unit, Unit> OpenCameraCommand { get; }
    public ReactiveCommand<Unit, Unit> BackToSelectCommand { get; }
    public ReactiveCommand<Unit, Unit> CreatePartyCommand { get; }
    public ReactiveCommand<Unit, Unit> ContinueSelectedCommand { get; }
    public ReactiveCommand<Unit, Unit> PauseCommand { get; }
    public ReactiveCommand<Unit, Unit> CloseCommand { get; }
    public ReactiveCommand<Unit, Unit> ExitViewCommand { get; }
    public ReactiveCommand<Unit, Unit> ClearConsoleCommand { get; }
    public ReactiveCommand<Unit, Unit> SetKiguCommand { get; }
    public ReactiveCommand<Unit, Unit> SetKinCommand { get; }
    public ReactiveCommand<Unit, Unit> SetKituCommand { get; }
    public ReactiveCommand<Unit, Unit> RePrintCommand { get; }

    private async Task RePrintBoxCodeAsync()
    {
        if (string.IsNullOrEmpty(GeneratedBoxCode)) return;
        try
        {
            await _devices.Printers.PrintLabelAsync(GeneratedBoxCode, "Короб", DateTime.Now.ToString("dd.MM.yyyy"));
            SetStatus("Код отправлен на перепечатку", true);
        }
        catch (Exception ex) { SetStatus($"Ошибка печати: {ex.Message}", false); }
    }

    public async Task LoadAsync()
    {
        await _agg.LoadAsync();
        Dispatcher.UIThread.Post(async () => await SyncAllAsync());

        if (_agg.IsAggregationActive)
        {
            //  Mode = AggregationMode.Scanner;
            SetStatus($"Продолжаем агрегацию партии «{CurrentPartyName}»", true);
        }
    }

    private async Task SyncAllAsync()
    {
        await SyncPartiesAsync();
        SyncScanned();
        RefreshDependent();
    }

    private bool _syncingParties;

    private async Task SyncPartiesAsync()
    {
        if (_syncingParties) return;
        _syncingParties = true;
        try
        {
            // сохраняем Id выделенной партии — по нему восстановим выделение после пересборки
            var selectedId = SelectedParty?.Party.Id;

            var rows = new List<PartyRow>();
            foreach (var p in _agg.Parties)
            {
                var aggregations = await _agg.GetClosedAggregationsAsync(p.Id.ToString());
                rows.Add(new PartyRow(p, aggregations));
            }

            Parties.Clear();
            foreach (var r in rows) Parties.Add(r);

            // восстановление выделения: по Id, а если не нашлось — по активной партии сервиса
            SelectedParty = Parties.FirstOrDefault(r => r.Party.Id == selectedId)
                            ?? Parties.FirstOrDefault(r => _agg.IsAggregationActive && r.Party.Name == _agg.CurrentPartyName);

            this.RaisePropertyChanged(nameof(Parties));
        }
        finally
        {
            _syncingParties = false;
        }
    }

    private void SyncScanned()
    {
        ScannedCodes.Clear();
        foreach (var code in _agg.ScannedCodes) ScannedCodes.Add(code);
        this.RaisePropertyChanged(nameof(ScannedCodes));
    }

    private void RefreshDependent()
    {
        this.RaisePropertyChanged(nameof(IsAggregationActive));
        this.RaisePropertyChanged(nameof(CurrentPartyName));
        this.RaisePropertyChanged(nameof(ScannedCount));
        this.RaisePropertyChanged(nameof(CounterText));
        this.RaisePropertyChanged(nameof(CanClose));
        this.RaisePropertyChanged(nameof(IsIdleHint));
    }

    private async Task CreatePartyAsync()
    {
        var name = NewPartyName.Trim();
        if (name.Length == 0) { SetStatus("Введите название партии", false); return; }
        if (IsAggregationActive) { SetStatus("Сначала закройте текущую агрегацию", false); return; }

        var gtin = NewPartyGtin.Trim();
        if (IsGtinRequired && gtin.Length == 0) { SetStatus($"Введите {GtinHint}", false); return; }

        ExitView();
        IsWaitingForConfirm = false;

        var party = await _agg.CreatePartyAsync(name, CisesType, gtin);
        NewPartyName = ""; NewPartyGtin = "";

        if (party is null) { SetStatus("Не удалось создать партию — смотрите консоль", false); return; }

        await SyncPartiesAsync();
        await _agg.SelectPartyAsync(party);
        Dispatcher.UIThread.Post(async () => await SyncAllAsync());

        // Mode = AggregationMode.Scanner;
         
        SetStatus($"Партия «{party.Name}» ({CisesType}) создана — сканируйте коды", true);
    }

    private async Task ContinueSelectedAsync()
    {
        if (IsAggregationActive) { SetStatus("Сначала закройте текущую агрегацию", false); return; }
        if (SelectedParty is null) { SetStatus("Выберите партию в списке", false); return; }

        var party = SelectedParty.Party;
        var result = await _agg.SelectPartyAsync(party);

        switch (result)
        {
            case PartySelectResult.ClosedView:
                await EnterViewModeAsync(party);
                break;
            case PartySelectResult.Busy:
                SetStatus("Агрегация уже активна в другой партии", false);
                break;
            default:
                ExitView();
                IsWaitingForConfirm = false;
                await SyncAllAsync();
                // Mode = AggregationMode.Scanner;
                SetStatus($"Партия «{CurrentPartyName}» — сканируйте коды", true);
                break;
        }
    }

    private async Task EnterViewModeAsync(Party party)
    {
        var closed = await _agg.GetLastClosedAggregationAsync(party.Id.ToString());
        if (closed is null) { SetStatus("Закрытый короб не найден", false); return; }

        ClosedPartyCodes.Clear();
        foreach (var code in closed.InternalCodes ?? new List<string>()) ClosedPartyCodes.Add(code);

        ViewPartyName = party.Name;
        ClosedAggregationInfo = $"Код короба (SSCC): {closed.Code}\nКодов в коробе: {closed.InternalCodesCount}\nДата закрытия: {closed.DateTimeCreate:dd.MM.yyyy HH:mm:ss}";

        IsViewMode = true;
        // Mode = AggregationMode.Scanner;
        await SyncAllAsync();
        SetStatus($"Партия «{party.Name}» закрыта — только просмотр, сканирование недоступно", true);
    }

    private void ExitView()
    {
        if (!IsViewMode) return;
        IsViewMode = false;
        ViewPartyName = "";
        ClosedAggregationInfo = "";
        ClosedPartyCodes.Clear();
    }

    private async Task PauseAsync()
    {
        await _agg.PauseCurrentAsync();
        await SyncAllAsync();
        IsWaitingForConfirm = false;
        Mode = AggregationMode.Select;
        SetStatus("Агрегация приостановлена", true);
    }

    private Avalonia.Media.Imaging.Bitmap _codeImage;
    public Avalonia.Media.Imaging.Bitmap CodeImage
    {
        get => _codeImage;
        set => this.RaiseAndSetIfChanged(ref _codeImage, value);
    }

    private async Task CloseAsync()
    {
        if (!IsWaitingForConfirm) await StartClosingSequenceAsync();
    }

    // ═══════════════════════════════════════════════════════════
    // ЛОГИКА СКАНИРОВАНИЯ (Камера / Сканер) 
    // ═══════════════════════════════════════════════════════════
    private async Task OnScanAsync(string code)
    {
        // Сделать привязку к количеству кодов к функции камеры  
        if (string.IsNullOrWhiteSpace(code)) return;
        if (IsViewMode) return;

        // Дебаунс: сканер шлёт одно считывание двумя событиями подряд
        if (code == _lastScanCode && (DateTime.Now - _lastScanTime).TotalMilliseconds < 800)
            return;
        _lastScanCode = code;
        _lastScanTime = DateTime.Now;

        // 1. Если мы ждем подтверждения закрытия
        if (IsWaitingForConfirm)
        {
            if (code == GeneratedBoxCode)
            {
                var result = await _agg.CloseCurrentAsync();
                await SyncAllAsync();

                IsWaitingForConfirm = false;
                GeneratedBoxCode = "";
                CodeImage = null;

                // остаёмся в текущем режиме устройства, счётчик — 0/N
                SetStatus($"Короб закрыт ({result.Sscc}) — агрегируйте следующий короб", true);
            }
            else
            {
                SetStatus("ОШИБКА: Отсканирован не тот код! Ожидается код закрытия короба.", false);
            }
            return;
        }

        // 2. Обычный процесс (Добавление/Удаление)
        if (ScanMode == ScanAction.Add){ 
            if (IsCameraMode)
            {
                if(CodesInRawCount != 1){
                    SetStatus("Для добавления кодов в агрегацию. Настройте кол-во кодов в ряду равное 1", false);
                    return;
                } 
            }

            // В короб нельзя добавлять коды коробов (КИТУ/SSCC) — только коды товара
            if (SelectedAggType == AggregationType.Box && await IsSsccLikeCode(code))
            {
                SetStatus("Это код короба (КИТУ), а не код товара — в короб его добавить нельзя", false);
                return;
            }
             
            var result = await _agg.HandleScanAsync(code);
            SyncScanned();
            RefreshDependent();
            SetStatus(result.Message, result.Accepted);

            // 3. Если достигли лимита -> Запускаем печать
            if (CanClose && !IsWaitingForConfirm)
                await StartClosingSequenceAsync();
        }
        else{
            if (IsCameraMode){
                if (CodesInRawCount != 1){
                    SetStatus("Для удаления кодов в агрегацию. Настройте кол-во кодов в ряду равное 1", false);
                    return;
                }
            }

            var result = await _agg.RemoveCodeAsync(code);
            SyncScanned();
            RefreshDependent();
            SetStatus(result.Message, result.Accepted);
        }
    }


    private async Task OnScanData(List<string> codes)
    {
         
    }

    // SSCC-подобный код: чистые 18 цифр или AI(00) + 18 цифр.
    // КИ DataMatrix содержит разделитель групп GS (0x1D) — значит, это не SSCC
    //private bool IsSsccLikeCode(string code)
    //{
    //    if (code.Contains('\x1D')) return false; // заменить на мою реализацию

    //    var digits = new string(code.Where(char.IsDigit).ToArray());
    //    if (digits.Length == 18) return true;                              // голый SSCC
    //    if (digits.Length == 20 && digits.StartsWith("00")) return true;   // SSCC с AI(00)
    //    return false;
    //}
     
    //    // SSCC-подобный код: чистые 18 цифр или AI(00) + 18 цифр.
    //    // КИ DataMatrix содержит разделитель групп GS (0x1D) — значит, это не SSCC



    private async Task<bool> IsSsccLikeCode(string code)
    {

        if (code.Contains('')) return false;

        var digits = new string(code.Where(char.IsDigit).ToArray());
        if (digits.Length < 18) return false;                              // голый SSCC

        if (digits.StartsWith("00")){
            var sscc = await _agg.GetSSCCByCodeAsync(code);
            return sscc != null;
        } // SSCC с AI(00)
        return false;
    }

    private async Task StartClosingSequenceAsync()
    {
        try
        {

            // IsSsccLikeCode 
            // Id выделенной партии, а если выделение потерялось — активной партии сервиса
            var partyId = SelectedParty?.Party.Id.ToString()
                          ?? _agg.CurrentPartyId?.ToString();

            if (partyId is null)
            {
                SetStatus("Партия не определена — выберите её в списке", false);
                return;
            }

            switch (SelectedAggType)
            {
                case AggregationType.Set:
                    SetStatus("ПОКА НЕ РЕАЛИЗОВАНО", false);
                    return;

                case AggregationType.Group:
                    SetStatus("ПОКА НЕ РЕАЛИЗОВАНО", false);
                    return;

                case AggregationType.Box:
                    {
                         
                        // если у агрегации до этого не было кода - мы просто показываем уведомление. Но не печатаем 
                          
                        var code = await _agg.GetFreeSSCCAndSetToParty(SelectedAggType, partyId);
                        if (code.Item1 is null){
                            SetStatus("ВНИМАНИЕ: Нет свободного кода КИТУ (КОРОБ)! Код не напечатан.", false);
                            return;
                        }

                        var isGenerated = await _codeImageGenerator.GenerateCodeImage(CodeType.SSCC, code.Item1);
                        if (!isGenerated) _log.Error("Ошибка генерации изображения кода");
                        else CodeImage = new("sscc.png");

                        if(code.Item2){
                            SetStatus("Короб собран ранее. Отсканируйте его для подтверждения создания агрегации!", true);
                            GeneratedBoxCode = code.Item1;
                            IsWaitingForConfirm = true;
                            return;
                        } // Код ранее уже распечатан 

                        await _devices.Printers.PrintLabelAsync(code.Item1);
                        SetStatus("Короб собран. Код отправлен на принтер. Отсканируйте его для подтверждения!", true);
                        GeneratedBoxCode = code.Item1;
                        IsWaitingForConfirm = true;
                        return;
                    }

                case AggregationType.Pallet:
                    {
                        var code = await _agg.GetFreeSSCCAndSetToParty(SelectedAggType, partyId);
                        if (code.Item1 is null){
                            SetStatus("ВНИМАНИЕ: Нет свободного кода КИТУ (ПАЛЛЕТ)! Код не напечатан.", false);
                            return;
                        } 

                        var isGenerated = await _codeImageGenerator.GenerateCodeImage(CodeType.SSCC, code.Item1);
                        if (!isGenerated) _log.Error("Ошибка генерации изображения кода");
                        else CodeImage = new("sscc.png"); // Пока хардкод
                         
                        if (code.Item2){ 
                            SetStatus("Короб собран ранее. Отсканируйте его для подтверждения создания агрегации!", true);
                            GeneratedBoxCode    = code.Item1;
                            IsWaitingForConfirm = true;
                            return;
                        } // Код ранее уже распечатан 

                        await _devices.Printers.PrintLabelAsync(code.Item1);
                        SetStatus("Паллет собран. Код отправлен на принтер. Отсканируйте его для подтверждения!", true);
                        GeneratedBoxCode = code.Item1;
                        IsWaitingForConfirm = true;
                        return;
                    }
            }
        }
        catch (Exception ex)
        {
            SetStatus($"Ошибка печати: {ex.Message}", false);
        }
    }

    private void SetStatus(string text, bool accepted)
    {
        StatusText = text;
        _lastAccepted = accepted;
        this.RaisePropertyChanged(nameof(StatusText));
        this.RaisePropertyChanged(nameof(HasStatus));
        this.RaisePropertyChanged(nameof(IsStatusVisible));
        this.RaisePropertyChanged(nameof(StatusBackground));
        this.RaisePropertyChanged(nameof(StatusForeground));
    }
}
