using IKAMark.Utils.Aggregations.Data.Repositories;
using IKAMark.Utils.Aggregations.Models;
using IKAMark.Utils.Aggregations.Services;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Reactive;
using System.Linq; 
using ReactiveUI;
using System;
using IKAMark.Utils.Aggregations.Models.Aggregations;


namespace IKAMark.Utils.Aggregations.ViewModels;


public class ExportViewModel : ViewModelBase
{

    public ExportViewModel(
        IAggregationRepository databaseService,
        ILogService log,
        IDialogService dialogs,
        IExcelExportService excel,
        INavigationService navigation,
        IDbErrorService dbErrors) : base(navigation){
        //_______________________________________________
        _databaseService = databaseService;
        _log = log;
        _dialogs = dialogs;
        _excel = excel;
        _navigation = navigation;
        _dbErrors = dbErrors;

        _selectedTypeOption = AggregationTypeOptions[0];
         
        ExportToExcelCommand    = ReactiveCommand.CreateFromTask(ExportToExcelAsync);
        LoadFromDatabaseCommand = ReactiveCommand.CreateFromTask(LoadFromDatabaseAsync);

        _ = LoadFromDatabaseAsync();
        _navigation = navigation;
    } 

    public ReactiveCommand<Unit, Unit> ExportToExcelCommand { get; }
    public ReactiveCommand<Unit, Unit> LoadFromDatabaseCommand { get; }

      
    private readonly IDbErrorService _dbErrors;
    private readonly IAggregationRepository _databaseService;
    private readonly ILogService _log;
    private readonly IDialogService _dialogs;
    private readonly IExcelExportService _excel;
    private readonly INavigationService _navigation;
      
    public List<string> ExportFormatOptions { get; } = new()
    {
        "Плоский (строка на каждый внутренний код)",
        "Сводный (агрегация одной строкой)"
    };

    private string _selectedExportFormat = "Плоский (строка на каждый внутренний код)";
    public string SelectedExportFormat
    {
        get => _selectedExportFormat;
        set
        {
            this.RaiseAndSetIfChanged(ref _selectedExportFormat, value);
            _log.Info($"📋 Формат выгрузки: {value}");
        }
    }

    /// <summary>Предпросмотр: отфильтрованные агрегации</summary>
    public ObservableCollection<Aggregation> FilteredAggregations { get; } = new();

    #region Фильтры
    private string _filterPartyId = string.Empty;
    public string FilterPartyId
    {
        get => _filterPartyId;
        set
        {
            this.RaiseAndSetIfChanged(ref _filterPartyId, value);
            _ = LoadFromDatabaseAsync();
        }
    }

    private AggregationType? _filterType;
    public AggregationType? FilterType
    {
        get => _filterType;
        set
        {
            this.RaiseAndSetIfChanged(ref _filterType, value);
            _ = LoadFromDatabaseAsync();
        }
    }

    private int? _filterMinCount;
    public int? FilterMinCount
    {
        get => _filterMinCount;
        set
        {
            this.RaiseAndSetIfChanged(ref _filterMinCount, value);
            _ = LoadFromDatabaseAsync();
        }
    }
    #endregion

    private bool _hasNoResults;
    public bool HasNoResults
    {
        get => _hasNoResults;
        set => this.RaiseAndSetIfChanged(ref _hasNoResults, value);
    }

    /// <summary>
    /// Опции для ComboBox типа агрегации 
    /// </summary>
    public List<AggregationTypeOption> AggregationTypeOptions { get; } = new()
    {
        new AggregationTypeOption { Value = null,                       DisplayName = "(Все типы)" },
        new AggregationTypeOption { Value = AggregationType.Container,  DisplayName = "Контейнер" },
        new AggregationTypeOption { Value = AggregationType.Pallet,     DisplayName = "Паллет" },
        new AggregationTypeOption { Value = AggregationType.Box,        DisplayName = "Короб" },
        new AggregationTypeOption { Value = AggregationType.DataMatrix, DisplayName = "Штука (код маркировки)" },
        new AggregationTypeOption { Value = AggregationType.Group,      DisplayName = "Групповая упаковка" },
        new AggregationTypeOption { Value = AggregationType.Set,        DisplayName = "Набор" },
        new AggregationTypeOption { Value = AggregationType.ATK,        DisplayName = "Таможенный код" }
    };


    private AggregationTypeOption _selectedTypeOption;
    public AggregationTypeOption SelectedTypeOption
    {
        get => _selectedTypeOption;
        set
        {
            this.RaiseAndSetIfChanged(ref _selectedTypeOption, value);
            FilterType = value?.Value;
        }
    }
     

    private async Task LoadFromDatabaseAsync()
    {
        try
        {
            var aggregations = await _databaseService.GetFilteredAsync(
                string.IsNullOrWhiteSpace(FilterPartyId) ? null : FilterPartyId,
                FilterType,
                FilterMinCount);

            FilteredAggregations.Clear();
            foreach (var agg in aggregations)
                FilteredAggregations.Add(agg);

            HasNoResults = FilteredAggregations.Count == 0;
        }
        catch (Exception ex)
        {
            await _dbErrors.ShowIfDbErrorAsync(ex);
            _log.Error($"Ошибка загрузки из БД: {ex.Message}");
        }
    }


    private async Task ExportToExcelAsync()
    {
        if (!FilteredAggregations.Any())
        {
            _log.Warn("Нет данных для выгрузки по указанным фильтрам.");
            return;
        }

        var file = await _dialogs.SaveExcelFileAsync($"Aggregations_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        if (file == null) return;

        try
        {
            await using var stream = await file.OpenWriteAsync();
            bool flatFormat = SelectedExportFormat == ExportFormatOptions[0];
            await _excel.ExportAsync(FilteredAggregations.ToList(), flatFormat, stream);
            _log.Info($"💾 Успешно выгружено {FilteredAggregations.Count} записей в Excel.");
        }
        catch (Exception ex)
        {
            _log.Error($"Ошибка сохранения Excel: {ex.Message}");
        }
    }
}


public class AggregationTypeOption
{
    public AggregationType? Value { get; set; }
    public string DisplayName { get; set; } = string.Empty;
}
