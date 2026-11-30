using IKAMark.Utils.Aggregations.Models;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.Services;

public interface ILabelTemplateService
{
    ObservableCollection<LabelTemplate> Templates { get; }

    Task LoadAsync();
    Task SaveAsync(LabelTemplate template);
    Task DeleteAsync(LabelTemplate template);
}

public class LabelTemplateService : ILabelTemplateService
{
    private static readonly string StorePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "IKAMark", "label_templates.json");

    private readonly ILogService _log;
    private bool _loaded;

    public ObservableCollection<LabelTemplate> Templates { get; } = new();

    public LabelTemplateService(ILogService log) => _log = log;

    public async Task LoadAsync()
    {
        if (_loaded) return;

        try
        {
            if (File.Exists(StorePath))
            {
                var list = JsonSerializer.Deserialize<LabelTemplate[]>(await File.ReadAllTextAsync(StorePath))
                           ?? Array.Empty<LabelTemplate>();

                foreach (var t in list.OrderByDescending(t => t.UpdatedAt))
                    Templates.Add(t);
            }
        }
        catch (Exception ex)
        {
            _log.Error($"Шаблоны этикеток: не удалось прочитать {StorePath}: {ex.Message}");
        }

        _loaded = true;
    }

    public async Task SaveAsync(LabelTemplate template)
    {
        template.Name = string.IsNullOrWhiteSpace(template.Name)
            ? $"Шаблон {DateTime.Now:dd.MM HH:mm}"
            : template.Name.Trim();

        template.UpdatedAt = DateTime.Now;

        if (!Templates.Contains(template))
        {
            template.Id = Templates.Count == 0 ? 1 : Templates.Max(t => t.Id) + 1;
            template.CreatedAt = template.UpdatedAt;
            Templates.Insert(0, template);
        }

        await PersistAsync();
        _log.Info($"Шаблон «{template.Name}» сохранён");
    }

    public async Task DeleteAsync(LabelTemplate template)
    {
        if (!Templates.Contains(template)) return;

        Templates.Remove(template);
        await PersistAsync();
        _log.Info($"Шаблон «{template.Name}» удалён");
    }

    private async Task PersistAsync()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(StorePath)!);
            await File.WriteAllTextAsync(StorePath, JsonSerializer.Serialize(Templates.ToArray()));
        }
        catch (Exception ex)
        {
            _log.Error($"Шаблоны этикеток: не удалось сохранить файл: {ex.Message}");
        }
    }
}
