using Avalonia.Threading;
using IKAMark.Utils.Aggregations.Core;
using IKAMark.Utils.Aggregations.Models;
using IKAMark.Utils.Aggregations.Services;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.ViewModels;

public enum AggregationMode { Select, Scanner, Camera }

public class AggregationViewModel : ViewModelBase
{
    private readonly IAggregationService _agg;
    private readonly IDeviceService _devices;
    private readonly ILogService _log;

    // ── Собственные коллекции вьюмодели ──
    // Обновляются только из UI-потока методом Sync*() — ListBox перерисовывается живьём.
    public ObservableCollection<Party> Parties { get; } = new();
    public ObservableCollection<string> ScannedCodes { get; } = new();

    // Консоль: живёт в LogService, сюда только прокидываем // ← свери имя свойства
    public ObservableCollection<string> Logs => _log.Logs;

    // ── Режим экрана ──
    private AggregationMode _mode = AggregationMode.Select;
    public AggregationMode Mode
    {
        get => _mode;
        set
        {
            this.RaiseAndSetIfChanged(ref _mode, value);
            this.RaisePropertyChanged(nameof(IsSelectMode));
            this.RaisePropertyChanged(nameof(IsScannerMode));
            this.RaisePropertyChanged(nameof(IsCameraMode));
        }
    }

    public bool IsSelectMode => Mode == AggregationMode.Select;
    public bool IsScannerMode => Mode == AggregationMode.Scanner;
    public bool IsCameraMode => Mode == AggregationMode.Camera;

    // ── Партия ──
    private Party? _selectedParty;
    public Party? SelectedParty
    {
        get => _selectedParty;
        set => this.RaiseAndSetIfChanged(ref _selectedParty, value);
    }

    private string _newPartyName = "";
    public string NewPartyName
    {
        get => _newPartyName;
        set => this.RaiseAndSetIfChanged(ref _newPartyName, value);
    }

    private string _newPartyGtin = "";
    public string NewPartyGtin
    {
        get => _newPartyGtin;
        set => this.RaiseAndSetIfChanged(ref _newPartyGtin, value);
    }

    // ── Тип агрегации: КИГУ / КИН / КИТУ ──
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

    public string GtinHint => IsKigu
        ? "GTIN групповой упаковки"
        : IsKin ? "GTIN кода набора"
        : "GTIN не требуется — пропишется нулями";

    // ── Состояние агрегации ──
    public bool IsAggregationActive => _agg.IsAggregationActive;
    public string CurrentPartyName => _agg.CurrentPartyName ?? "Партия не выбрана";
    public string CounterText => $"{_agg.ScannedCount} / {_agg.MaxCodes}";

    public bool CanClose => IsAggregationActive && _agg.ScannedCount == _agg.MaxCodes;

    public string ScannerStatus =>
        _devices.ActiveScanner is not null
            ? "Сканер подключен"
            : "Сканер не подключен — зайдите в «Устройства»";

    public int MaxCodes
    {
        get => _agg.MaxCodes;
        set
        {
            if (value < 1) value = 1;
            _agg.MaxCodes = value;
            // Поднимаем всё сами, не дожидаясь события сервиса
            this.RaisePropertyChanged(nameof(MaxCodes));
            this.RaisePropertyChanged(nameof(CounterText));
            this.RaisePropertyChanged(nameof(CanClose));
        }
    }

    // Статус последней операции
    public string StatusText { get; private set; } = "";
    public bool HasStatus => StatusText.Length > 0;
    public string StatusBackground => _lastAccepted ? "#F0FDF4" : "#FEF2F2";
    public string StatusForeground => _lastAccepted ? "#166534" : "#B91C1C";
    private bool _lastAccepted = true;

    // Команды   
    public ReactiveCommand<Unit, Unit> OpenScannerCommand { get; }
    public ReactiveCommand<Unit, Unit> OpenCameraCommand { get; }
    public ReactiveCommand<Unit, Unit> BackToSelectCommand { get; }
    public ReactiveCommand<Unit, Unit> CreatePartyCommand { get; }
    public ReactiveCommand<Unit, Unit> ContinueSelectedCommand { get; }
    public ReactiveCommand<Unit, Unit> PauseCommand { get; }
    public ReactiveCommand<Unit, Unit> CloseCommand { get; }
    public ReactiveCommand<Unit, Unit> ClearConsoleCommand { get; }
    public ReactiveCommand<Unit, Unit> SetKiguCommand { get; }
    public ReactiveCommand<Unit, Unit> SetKinCommand { get; }
    public ReactiveCommand<Unit, Unit> SetKituCommand { get; }

    public AggregationViewModel(
        IAggregationService agg,
        IDeviceService devices,
        ILogService log,
        INavigationService navigation) : base(navigation)
    {
        _agg = agg;
        _devices = devices;
        _log = log;
         
        OpenScannerCommand = ReactiveCommand.Create(() =>
        {
            Mode = AggregationMode.Scanner;
            SetStatus("", true);
        });
        OpenCameraCommand = ReactiveCommand.Create(() => { Mode = AggregationMode.Camera; });
        BackToSelectCommand = ReactiveCommand.Create(() => { Mode = AggregationMode.Select; });

        CreatePartyCommand = ReactiveCommand.CreateFromTask(CreatePartyAsync);
        ContinueSelectedCommand = ReactiveCommand.CreateFromTask(ContinueSelectedAsync);
        PauseCommand = ReactiveCommand.CreateFromTask(PauseAsync);
        CloseCommand = ReactiveCommand.CreateFromTask(CloseAsync,
            this.WhenAnyValue(x => x.CanClose));
        ClearConsoleCommand = ReactiveCommand.Create(() => { _log.Logs.Clear(); }); // ← свери метод очистки

        SetKiguCommand = ReactiveCommand.Create(() => { CisesType = "КИГУ"; });
        SetKinCommand = ReactiveCommand.Create(() => { CisesType = "КИН"; });
        SetKituCommand = ReactiveCommand.Create(() => { CisesType = "КИТУ"; });

        // Состояние агрегации изменилось в сервисе — синхронизируем зеркала и зависимые свойства
        _agg.PropertyChanged += (_, _) => Dispatcher.UIThread.Post(SyncAll);

        // Подключение/обрыв сканера меняет строку статуса
        _devices.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(IDeviceService.ActiveConfigId))
                this.RaisePropertyChanged(nameof(ScannerStatus));
        };

        // Живые сканы. Событие приходит из фонового потока сканера — все действия
        // с состоянием и коллекциями выполняем строго через UI-диспетчер, по очереди
        _devices.Scanned += (code, type, func) =>
        {
            if (!IsScannerMode) return;
            _ = Dispatcher.UIThread.InvokeAsync(async () => await OnScanAsync(code));
        };
    }

    /// <summary>Вызывается из code-behind при каждом создании view: грузит партии и набор.</summary>
    public async Task LoadAsync()
    {
        await _agg.LoadAsync(); // внутри защита от повторного входа при активной агрегации
        Dispatcher.UIThread.Post(SyncAll);

        if (_agg.IsAggregationActive)
        {
            Mode = AggregationMode.Scanner;
            SetStatus($"Продолжаем агрегацию партии «{CurrentPartyName}»", true);
        }
    }

    // ── Синхронизация зеркал коллекций (только UI-поток) ──

    private void SyncAll()
    {
        SyncParties();
        SyncScanned();
        RefreshDependent();
    }

    private void SyncParties()
    {
        Parties.Clear();
        foreach (var p in _agg.Parties) Parties.Add(p);
        this.RaisePropertyChanged(nameof(Parties));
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
        this.RaisePropertyChanged(nameof(CounterText));
        this.RaisePropertyChanged(nameof(CanClose));
    }
     
 
    // Создание новой партии  

    private async Task CreatePartyAsync()
    {
        var name = NewPartyName.Trim();

        if (name.Length == 0) { SetStatus("Введите название партии", false); return; }
        if (IsAggregationActive) { SetStatus("Сначала закройте текущую агрегацию", false); return; }

        var gtin = NewPartyGtin.Trim();
        if (IsGtinRequired && gtin.Length == 0)
        {
            SetStatus($"Введите {GtinHint}", false);
            return;
        }

        var party = await _agg.CreatePartyAsync(name, CisesType, gtin);
        NewPartyName = "";
        NewPartyGtin = "";

        if (party is null)
        {
            SetStatus("Не удалось создать партию — смотрите консоль", false);
            return;
        }

        SyncParties(); // партия появляется в списке немедленно
        await _agg.SelectPartyAsync(party);
        SyncAll();

        Mode = AggregationMode.Scanner;
        SetStatus($"Партия «{party.Name}» ({CisesType}) создана — сканируйте коды", true);
    }

    // ── Продолжение существующей партии ──

    private async Task ContinueSelectedAsync()
    {
        if (IsAggregationActive) { SetStatus("Сначала закройте текущую агрегацию", false); return; }
        if (SelectedParty is null) { SetStatus("Выберите партию в списке", false); return; }

        await _agg.SelectPartyAsync(SelectedParty);
        SyncAll();
        Mode = AggregationMode.Scanner;
        SetStatus($"Партия «{CurrentPartyName}» — сканируйте коды", true);
    }

    // ── Пауза: короб сохраняется в БД, партия отпускается ──

    private async Task PauseAsync()
    {
        await _agg.PauseCurrentAsync();
        SyncAll();
        Mode = AggregationMode.Select;
        SetStatus("Агрегация приостановлена — короб сохранён, можно вернуться позже", true);
    }

    private async Task CloseAsync()
    {
        var result = await _agg.CloseCurrentAsync();
        SyncAll();

        SetStatus(result.Sscc is not null
            ? $"{result.Message}. Код короба: {result.Sscc} — отправлен на принтер"
            : result.Message, result.Accepted);
    }

    // ── Обработка скана ──

    private async Task OnScanAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return;

        var result = await _agg.HandleScanAsync(code);

        SyncScanned();
        RefreshDependent();
        SetStatus(result.Message, result.Accepted);
    }

    private void SetStatus(string text, bool accepted)
    {
        StatusText = text;
        _lastAccepted = accepted;
        this.RaisePropertyChanged(nameof(StatusText));
        this.RaisePropertyChanged(nameof(HasStatus));
        this.RaisePropertyChanged(nameof(StatusBackground));
        this.RaisePropertyChanged(nameof(StatusForeground));
    }
}