using Avalonia.Threading;
using IKAMark.Utils.Aggregations.Core;
using IKAMark.Utils.Aggregations.Models;
using IKAMark.Utils.Aggregations.Services;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.ViewModels;

public class LabelEditorViewModel : ViewModelBase
{
    private readonly ILabelTemplateService _templates;
    private readonly IDeviceService _devices;
    private readonly IDialogService _dialogs;
    private readonly ILogService _log;

    public ObservableCollection<LabelTemplate> Rows => _templates.Templates;

    /// <summary>Принтеры из списка устройств — только им можно назначать шаблон.</summary>
    public ObservableCollection<string> PrinterNames { get; } = new();

    private string? _selectedPrinter;
    public string? SelectedPrinter
    {
        get => _selectedPrinter;
        set => this.RaiseAndSetIfChanged(ref _selectedPrinter, value);
    }

    private LabelTemplate? _selected;
    public LabelTemplate? SelectedTemplate
    {
        get => _selected;
        set
        {
            if (_selected is not null)
                _selected.PropertyChanged -= OnTemplatePropertyChanged;

            this.RaiseAndSetIfChanged(ref _selected, value);

            if (_selected is not null)
                _selected.PropertyChanged += OnTemplatePropertyChanged;

            this.RaisePropertyChanged(nameof(HasSelection));
            this.RaisePropertyChanged(nameof(PreviewText));
            this.RaisePropertyChanged(nameof(AssignedToText));
        }
    }

    public bool HasSelection => SelectedTemplate is not null;

    /// <summary>Кому шаблон сейчас назначен (по конфигам устройств).</summary>
    public string AssignedToText
    {
        get
        {
            if (SelectedTemplate is null) return "";

            var owners = _devices.Devices
                .Where(c => c.Kind == DeviceKind.Printer && c.PrinterTemplate == SelectedTemplate.Content)
                .Select(c => c.Name)
                .ToList();

            return owners.Count == 0
                ? "Шаблон не назначен ни одному принтеру"
                : $"Назначен: {string.Join(", ", owners)}";
        }
    }

    private string _filter = "";
    public string Filter
    {
        get => _filter;
        set
        {
            this.RaiseAndSetIfChanged(ref _filter, value);
            ApplyFilter();
        }
    }

    public ObservableCollection<LabelTemplate> FilteredRows { get; } = new();

    private void ApplyFilter()
    {
        var f = _filter?.Trim() ?? "";

        FilteredRows.Clear();
        foreach (var t in _templates.Templates.Where(t =>
                     f.Length == 0 ||
                     t.Name.Contains(f, StringComparison.OrdinalIgnoreCase)))
            FilteredRows.Add(t);

        // Выбранный шаблон скрыт фильтром — снимаем выбор, чтобы не редактировать «невидимое»
        if (SelectedTemplate is not null && !FilteredRows.Contains(SelectedTemplate))
            SelectedTemplate = FilteredRows.FirstOrDefault();
    }


    /// <summary>Превью: плейсхолдеры заменены примерными значениями.</summary>
    public string PreviewText
    {
        get
        {
            var content = SelectedTemplate?.Content ?? "";
            if (content.Length == 0) return "";

            return content
                .Replace("_code_", "0104615177411226221151*F&b0RoF=pxЕ91FFD0Е92dGVzDdlJdKT0hdXam")
                .Replace("_first_", "0104615177411226221151")
                .Replace("_second_", "F&b0RoF=pxЕ91FFD0Е92dGVz")
                .Replace("_date_", DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
        }
    }

    public string StatusText { get; private set; } = "";
    public bool HasStatus => StatusText.Length > 0;
    public string StatusBackground => _lastOk ? "#F0FDF4" : "#FEF2F2";
    public string StatusForeground => _lastOk ? "#166534" : "#B91C1C";
    private bool _lastOk = true;
     
    public ReactiveCommand<Unit, Unit> NewCommand { get; }
    public ReactiveCommand<Unit, Unit> SaveCommand { get; }
    public ReactiveCommand<Unit, Unit> DeleteCommand { get; }
    public ReactiveCommand<Unit, Unit> AssignCommand { get; }

    public LabelEditorViewModel(
        ILabelTemplateService templates,
        IDeviceService devices,
        IDialogService dialogs,
        ILogService log,
        INavigationService navigation) : base(navigation)
    {
        _templates = templates;
        _devices = devices;
        _dialogs = dialogs;
        _log = log;
         
        NewCommand = ReactiveCommand.CreateFromTask(NewAsync);
        SaveCommand = ReactiveCommand.CreateFromTask(SaveAsync);
        DeleteCommand = ReactiveCommand.CreateFromTask(DeleteAsync);
        AssignCommand = ReactiveCommand.CreateFromTask(AssignAsync);
    }

    public async Task LoadAsync()
    {
        await _templates.LoadAsync();
        _templates.Templates.CollectionChanged += (_, _) => ApplyFilter();
        ApplyFilter();
        RefreshPrinters();
        Dispatcher.UIThread.Post(() =>
        {
            if (SelectedTemplate is null)
                SelectedTemplate = Rows.FirstOrDefault();
        });
    }

    private void RefreshPrinters()
    {
        PrinterNames.Clear();
        foreach (var c in _devices.Devices.Where(c => c.Kind == DeviceKind.Printer))
            PrinterNames.Add(c.Name);

        if (SelectedPrinter is null || !PrinterNames.Contains(SelectedPrinter))
            SelectedPrinter = PrinterNames.FirstOrDefault();
    }


    private void OnTemplatePropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(LabelTemplate.Content))
        {
            this.RaisePropertyChanged(nameof(PreviewText));
            this.RaisePropertyChanged(nameof(AssignedToText));
        }
    }

    private async Task NewAsync()
    {
        var template = new LabelTemplate
        {
            Name = $"Шаблон {DateTime.Now:dd.MM HH:mm}",
            Content = "_code_",
        };

        await _templates.SaveAsync(template);
        SelectedTemplate = template;
        SetStatus($"Создан «{template.Name}» — отредактируйте и сохраните", true);
    }

    private async Task SaveAsync()
    {
        if (SelectedTemplate is null) { SetStatus("Шаблон не выбран", false); return; }

        await _templates.SaveAsync(SelectedTemplate);
        SetStatus($"Шаблон «{SelectedTemplate.Name}» сохранён", true);
    }

    private async Task DeleteAsync()
    {
        if (SelectedTemplate is null) { SetStatus("Шаблон не выбран", false); return; }

        var ok = await _dialogs.ConfirmAsync(
            "Удалить шаблон?",
            $"Шаблон «{SelectedTemplate.Name}» будет удалён без возможности восстановления.");

        if (!ok) return;

        var name = SelectedTemplate.Name;
        await _templates.DeleteAsync(SelectedTemplate);
        SelectedTemplate = Rows.FirstOrDefault();
        SetStatus($"Шаблон «{name}» удалён", true);
    }

    /// <summary>Назначить шаблон выбранному принтеру: копируем содержимое в его конфиг.</summary> 
    private async Task AssignAsync()
    {
        if (SelectedTemplate is null) { SetStatus("Шаблон не выбран", false); return; }
        if (SelectedPrinter is null) { SetStatus("Выберите принтер из устройств", false); return; }

        var config = _devices.Devices.FirstOrDefault(c => c.Kind == DeviceKind.Printer && c.Name == SelectedPrinter);
        if (config is null) { SetStatus($"Принтер «{SelectedPrinter}» не найден в устройствах", false); return; }

        // Сначала сохраняем сам шаблон: назначение копирует его текущее содержимое
        await _templates.SaveAsync(SelectedTemplate);

        config.PrinterTemplate = SelectedTemplate.Content;
        _devices.Update(config); // внутри — Save() в devices.json

        SetStatus($"Шаблон «{SelectedTemplate.Name}» назначен принтеру «{SelectedPrinter}»", true);
        this.RaisePropertyChanged(nameof(AssignedToText));
    }


    private void SetStatus(string text, bool ok)
    {
        StatusText = text;
        _lastOk = ok;
        this.RaisePropertyChanged(nameof(StatusText));
        this.RaisePropertyChanged(nameof(HasStatus));
        this.RaisePropertyChanged(nameof(StatusBackground));
        this.RaisePropertyChanged(nameof(StatusForeground));
    }
}
