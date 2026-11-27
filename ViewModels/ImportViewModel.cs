using IKAMark.Utils.Aggregations.Data.Repositories;
using IKAMark.Utils.Aggregations.Mapping;
using IKAMark.Utils.Aggregations.Models;
using IKAMark.Utils.Aggregations.Services;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.ViewModels;

public class ImportViewModel : ViewModelBase
{
    private readonly IAggregationRepository _databaseService;
    private readonly ILogService _log;
    private readonly IDialogService _dialogs;
    private readonly INavigationService _navigation;
     
    // Журнал общий для всего приложения
    public ObservableCollection<string> Logs => _log.Logs;

    /// <summary>Полный список загруженных агрегаций</summary>
    public ObservableCollection<Aggregation> LoadedAggregations { get; } = new();

    /// <summary>Сводка по типам для экрана загрузки</summary>
    public ObservableCollection<TypeStatItem> TypeStats { get; } = new();

    public ReactiveCommand<Unit, Unit> GoToMenuCommand { get; }
    public ReactiveCommand<Unit, Unit> SelectFilesCommand { get; }
    public ReactiveCommand<Unit, Unit> LoadFromDatabaseCommand { get; }
     

    public ImportViewModel(
        IAggregationRepository databaseService,
        ILogService log,
        IDialogService dialogs,
        INavigationService navigation)
    {
        _databaseService = databaseService;
        _log = log;
        _dialogs = dialogs;
        _navigation = navigation;

        GoToMenuCommand = ReactiveCommand.Create(() => _navigation.NavigateTo<MenuViewModel>());
        SelectFilesCommand = ReactiveCommand.CreateFromTask(SelectFilesAsync);
        LoadFromDatabaseCommand = ReactiveCommand.CreateFromTask(LoadFromDatabaseAsync);

        // Загрузка сводки при первом показе экрана
        _ = LoadFromDatabaseAsync();
    }

    private async Task LoadFromDatabaseAsync()
    {
        try
        {
            _log.Info("🔄 Загрузка данных из базы данных...");

            var aggregations = await _databaseService.GetFilteredAsync(null, null, null);

            LoadedAggregations.Clear();
            foreach (var agg in aggregations)
                LoadedAggregations.Add(agg);

            _log.Info($"✅ Загружено {aggregations.Count} агрегаций из БД");

            TypeStats.Clear();
            foreach (var group in aggregations.GroupBy(a => a.Type).OrderBy(g => (short)g.Key))
                TypeStats.Add(new TypeStatItem
                {
                    TypeName = TypeMappings.MapTypeName(group.Key),
                    Count = group.Count()
                });
            TypeStats.Add(new TypeStatItem { TypeName = "Всего", Count = aggregations.Count });
        }
        catch (Exception ex)
        {
            _log.Error($"Ошибка загрузки из БД: {ex.Message}");
        }
    }

    private async Task SelectFilesAsync()
    {
        var files = await _dialogs.PickTextFilesAsync();
        if (files == null || files.Count == 0) return;

        int successCount = 0;

        foreach (var file in files)
        {
            var fileName = Path.GetFileName(file.Path.LocalPath);
            if (!fileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
            {
                _log.Warn($"Пропущено: {fileName} (неверный тип файла)");
                continue;
            }

            try
            {
                await using var stream = await file.OpenReadAsync();
                using var reader = new StreamReader(stream);
                var internalCodes = new List<string>();
                string? line;

                while ((line = await reader.ReadLineAsync()) != null)
                {
                    var cleaned = line.Trim();
                    if (!string.IsNullOrEmpty(cleaned)) internalCodes.Add(cleaned);
                }

                var aggregationCode = Path.GetFileNameWithoutExtension(fileName);
                var agg = new Aggregation
                {
                    Id = DateTime.UtcNow.Ticks,
                    Code = aggregationCode,
                    DateTimeCreate = DateTime.Now,
                    Type = AggregationType.Pallet,
                    Status = AggregationStatus.Активна,
                    PartyId = "PARTY-001",
                    InternalCodes = internalCodes
                };

                await _databaseService.SaveAsync(agg);

                successCount++;
                _log.Info($"Успешно загружено: {successCount} из {files.Count}");
                _ = LoadFromDatabaseAsync();
            }
            catch (Exception ex)
            {
                _log.Error($"Ошибка чтения {fileName}: {ex.Message}");
            }
        }
        _log.Info($"🎉 Итого успешно загружено: {successCount} из {files.Count}");
    }
}

public class TypeStatItem
{
    public string TypeName { get; set; } = string.Empty;
    public int Count { get; set; }
}
