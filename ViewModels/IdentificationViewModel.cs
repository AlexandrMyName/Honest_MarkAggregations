using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using IKAMark.Utils.Aggregations.Data.Repositories;
using IKAMark.Utils.Aggregations.Models;
using IKAMark.Utils.Aggregations.Models.Aggregations;
using IKAMark.Utils.Aggregations.Services;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Reactive;
using System.Reactive.Concurrency;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.ViewModels;

// Идентификация кодов маркировки                 |
// Наполнение документов и синхронизация статусов |
// Отправка отчётов о расформировании упаковок    |
// Подготовить документацию                       |

internal class IdentificationViewModel : ViewModelBase
{
    private readonly IDeviceService _devices;
    private readonly ILogService _log;
    private readonly ICodeImageGenerator _codeImageGenerator;
    private readonly IDocumentRepository _repository;
    private readonly IHonestSignClient _honestSign;

    public IdentificationViewModel(IDeviceService devices, ILogService log, INavigationService navigation,
        ICodeImageGenerator codeImageGenerator, IDocumentRepository repository, IHonestSignClient honestSignClient)
        : base(navigation)
    {
        _devices = devices;
        _log = log;
        _codeImageGenerator = codeImageGenerator;
        _repository = repository;
        _honestSign = honestSignClient;


        _saveTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        _saveTimer.Tick += (_, _) =>
        {
            _saveTimer.Stop();
            _ = SaveAsyncSafe();
        };



        NewCommand = ReactiveCommand.Create(CreateDocument);
        DeleteCommand = ReactiveCommand.CreateFromTask(DeleteDocumentAsync);
        DisbandCommand = ReactiveCommand.CreateFromTask(onDisbandBtnClicked);
        WithdrowFromCirculation = ReactiveCommand.CreateFromTask(onWithdrowFromCirculation_BtnClicked);

        ClearConsoleCommand = ReactiveCommand.Create(Logs.Clear);
        ToggleConsoleCommand = ReactiveCommand.Create(() => { IsConsoleVisible = !IsConsoleVisible; });
        IsConsoleVisible = true; // консоль открыта по умолчанию

        _devices.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(IDeviceService.ActiveScannerConfigId))
                this.RaisePropertyChanged(nameof(ScannerStatus));
        };

        _devices.Scanned += (code, type, func) =>
        {
            Dispatcher.UIThread.Post(async () => await OnScanAsync(code));
        };

        Documents.CollectionChanged += (_, _) => RebuildFilteredList();

        _ = LoadDocumentsAsync(); // асинхронная загрузка сохранённых документов
    }

    // ---------- Консоль ----------

    private bool _isConsoleVisible;
    public bool IsConsoleVisible
    {
        get => _isConsoleVisible;
        set => this.RaiseAndSetIfChanged(ref _isConsoleVisible, value);
    }
 

    public ObservableCollection<string> Logs => _log.Logs;

    public ReactiveCommand<Unit, Unit> ToggleConsoleCommand { get; }
    public ReactiveCommand<Unit, Unit> ClearConsoleCommand { get; }

    private void LogToConsole(string message) =>
        Logs.Add($"[{DateTime.Now:HH:mm:ss}] {message}");

    // ---------- Загрузка и сохранение ----------

    private async Task LoadDocumentsAsync()
    {
        var docs = await _repository.LoadAsync();

        await Dispatcher.UIThread.InvokeAsync(() =>
        {
            foreach (var doc in docs)
            {
                doc.PropertyChanged += OnDocumentPropertyChanged;
                Documents.Add(doc);
            }

            SelectedDocument = FilteredDocuments.FirstOrDefault();
            SetStatus(Documents.Count > 0 ? $"Загружено документов: {Documents.Count}" : "", false);
        });
    }

    private readonly DispatcherTimer _saveTimer;

    /// <summary>Дебаунс сохранения: файл пишется через 2 секунды после последнего изменения.</summary>
    private void SaveInBackground()
    {
        _saveTimer.Stop();
        _saveTimer.Start();
    }

    private async Task SaveAsyncSafe()
    {
        try { await _repository.SaveAsync(Documents); }
        catch (Exception ex)
        {
            _log.Error($"Не удалось сохранить документы: {ex.Message}");
            LogToConsole($"[SAVE] Не удалось сохранить документы: {ex.Message}");
        }
    }

    // ---------- Документы ----------

    public ObservableCollection<DocumentModel> Documents { get; } = new();
    public ObservableCollection<DocumentModel> FilteredDocuments { get; } = new();

    private string _filter = "";
    public string Filter
    {
        get => _filter;
        set
        {
            if (this.RaiseAndSetIfChanged(ref _filter, value) is not null)
                RebuildFilteredList();
        }
    }

    private DocumentModel? _selectedDocument;
    public DocumentModel? SelectedDocument
    {
        get => _selectedDocument;
        set
        {
            this.RaiseAndSetIfChanged(ref _selectedDocument, value);
            this.RaisePropertyChanged(nameof(HasSelection));
        }
    }

    public bool HasSelection => SelectedDocument is not null;

    private void RebuildFilteredList()
    {
        var selected = SelectedDocument;

        FilteredDocuments.Clear();
        foreach (var d in Documents.Where(d =>
                     string.IsNullOrWhiteSpace(Filter) ||
                     d.Name.Contains(Filter, StringComparison.OrdinalIgnoreCase)))
        {
            FilteredDocuments.Add(d);
        }

        if (FilteredDocuments.Count > 0)
            SelectedDocument = FilteredDocuments.Contains(selected) ? selected : FilteredDocuments[0];
        else
            SelectedDocument = null;
    }

    // ---------- Команды ----------

    public ReactiveCommand<Unit, Unit> NewCommand { get; }
    public ReactiveCommand<Unit, Unit> DeleteCommand { get; }
    public ReactiveCommand<Unit, Unit> DisbandCommand { get; }
    public ReactiveCommand<Unit, Unit> WithdrowFromCirculation { get; }


    private void CreateDocument()
    {

        var doc = new DocumentModel
        {
            Name = $"Документ {Documents.Count + 1}",
            IsExpanded = true,
        };

        doc.PropertyChanged += OnDocumentPropertyChanged;

        Documents.Add(doc);
        SelectedDocument = doc;
        SaveInBackground();
        SetStatus("Создан новый документ — сканируйте коды", false);
    }


    private async Task DeleteDocumentAsync()
    {
        if (SelectedDocument is not { } doc) return;

        Documents.Remove(doc);
        SaveInBackground();
        SetStatus($"Документ «{doc.Name}» удалён", false);

        await Task.CompletedTask;
    }


    private void OnDocumentPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(DocumentModel.Name))
        {
            this.RaisePropertyChanged(nameof(FilteredDocuments));
            SaveInBackground(); // переименовали — сохранили
        }
    }

    // ---------- Сканер и статусы ----------
    public string ScannerStatus => _devices.ActiveScanner is not null
        ? "Сканер подключен"
        : "Сканер не подключен — зайдите в «Устройства»";

    private Bitmap _scanImage;
    public Bitmap ScanImage
    {
        get => _scanImage;
        set => this.RaiseAndSetIfChanged(ref _scanImage, value);
    }
    

    private async Task OnScanAsync(string code)
    {

        if (SelectedDocument is not { } doc){
            SetStatus("Сначала выберите или создайте документ", true);
            return;
        }

        var isGenerated = await _codeImageGenerator.GenerateCodeImage(
            code.Length < 30 ? CodeType.SSCC : CodeType.DataMatrix, code);
          
        Dispatcher.UIThread?.Invoke(() => {
            if (!isGenerated) _log.Error("Ошибка генерации изображения кода");
            else ScanImage = new Bitmap(code.Length < 30 ? "sscc.png" : "dataMatrix.png");
        });

        if (doc.Codes.Any(c => c.Code == code)){
            SetStatus("Код уже в документе", true);
            return;
        }

        var codeInfo = await GetCodeInfo(code);

        if (codeInfo == null){
            var err = "Ошибка запроса информации о коде. Смотрите ответ от сервиса HonestSign в консоли";
            SetStatus(err, true);
            _log.Error(err);
            return;
        }

        doc.ParentCode = codeInfo.Parent;
        SaveInBackground();
        SetStatus($"Установлен родительский код: {code}", false);
         
        var statusDesk  = CisDictionaries.Status(codeInfo.Status);
        var tunoverType = CisDictionaries.TurnoverType(codeInfo.TurnoverType);

        doc.Codes.Add(new CodeInfoModel
        {
            Code            = code,
            Status          = statusDesk,
            Parent          = doc.ParentCode ?? "-",
            TurnoverType    = tunoverType,
            ProductWeightGr = codeInfo.ProductWeightGr ?? "-",
            ExpirationDate  = codeInfo.ExpirationDate ?? "-",
            IntroducedDate  = codeInfo.IntroducedDate ?? "-", 
        });

        doc.Refresh();
        SaveInBackground();
        SetStatus($"Код добавлен: {code}", false);
    }
    

    // {"010438112255251321534i,l91FFD092dGVzdKm3E9H6OuAJVHD+bj5gHTFMZYYj+F+P3f427mA=",
    // 0104381122552513215-k>rB91FFD092dGVzdJvje8My/6NAR4s8dLlJTpqsi2n2oUps3HIeEN8=,
    // 0104381122552513215:HziF91FFD092dGVzdLKLpsMhiKqdKmdwmQVx/t97fhjuw4LE5ZshZ1M=}


    private async Task<CodeInfoModel?> GetCodeInfo(string code)
    {

        try
        {   
            var infos = await _honestSign.GetCisesInfoAsync(new List<string> { code });
            if (infos == null) return null;

            if (infos.Count > 0)
            {
                var cisInfo = infos.First();

                var codeInfoModel = new CodeInfoModel{
                    Code   = code,
                    Status = cisInfo.result.status,
                    Parent = string.Empty,

                };
                 
                codeInfoModel.Parent = cisInfo.result.parent ?? "-"; 
                return codeInfoModel;
            }
            return null;
        }
        catch (Exception ex){
            _log.Error($"Не удалось проверить коды в HonestSign: {ex.Message}");
            return null;
        }
    }

    // ---------- Статус ----------
    private string _statusText = "";
    public string StatusText { get => _statusText; set => this.RaiseAndSetIfChanged(ref _statusText, value); }

    private IBrush? _statusBackground;
    public IBrush? StatusBackground { get => _statusBackground; set => this.RaiseAndSetIfChanged(ref _statusBackground, value); }

    private IBrush? _statusForeground;
    public IBrush? StatusForeground { get => _statusForeground; set => this.RaiseAndSetIfChanged(ref _statusForeground, value); }

    public bool HasStatus => !string.IsNullOrEmpty(StatusText);

    private void SetStatus(string message, bool isError)
    {
        StatusText = message;
        StatusBackground = isError ? new SolidColorBrush(Color.FromRgb(0xFE, 0xF2, 0xF2)) : new SolidColorBrush(Color.FromRgb(0xF0, 0xFD, 0xF4));
        StatusForeground = isError ? new SolidColorBrush(Color.FromRgb(0xB9, 0x1C, 0x1C)) : new SolidColorBrush(Color.FromRgb(0x16, 0x65, 0x34));
        this.RaisePropertyChanged(nameof(HasStatus));
    }

    // ---------- Действия ---------- 
    private async Task onDisbandBtnClicked()
    {
        if (SelectedDocument is not { } doc) return;

        // TODO: вызов сервиса расформирования
        foreach (var c in doc.Codes.Where(c => c.Status == "Добавлен"))
            c.Status = "Расформирован";
        doc.Refresh();
        SaveInBackground();
        SetStatus("Упаковка расформирована", false);
    }

    private async Task onWithdrowFromCirculation_BtnClicked() { }
}
