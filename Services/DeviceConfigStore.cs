using IKAMark.Utils.Aggregations.Core;
using IKAMark.Utils.Aggregations.Models;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace IKAMark.Utils.Aggregations.Services;

public interface IDeviceStore
{
    ObservableCollection<DeviceConfig> Devices { get; }
    void Load();
    void Save();
    void Upsert(DeviceConfig config);
    void Remove(DeviceConfig config);
}


public class DeviceConfigStore : IDeviceStore
{

    private static readonly string StorePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "IKAMark", "devices.json");

    private readonly ILogService _log;
    public ObservableCollection<DeviceConfig> Devices { get; } = new();

    public DeviceConfigStore(ILogService log) => _log = log;

    public void Load()
    {
        Devices.Clear();

        if (!File.Exists(StorePath)) return;

        try
        {
            var list = JsonSerializer.Deserialize<DeviceConfig[]>(File.ReadAllText(StorePath))
                       ?? Array.Empty<DeviceConfig>();
            foreach (var d in list) Devices.Add(d);
        }
        catch (Exception ex)
        {
            _log.Error($"Устройства: не удалось прочитать {StorePath}: {ex.Message}");
        }
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(StorePath)!);
            File.WriteAllText(StorePath, JsonSerializer.Serialize(Devices.ToArray(), new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex)
        {
            _log.Error($"Устройства: не удалось сохранить {StorePath}: {ex.Message}");
        }
    }

    public void Upsert(DeviceConfig config)
    {
        var existing = Devices.FirstOrDefault(d => d.Id == config.Id);
        if (existing is null) Devices.Add(config);
        else
        {
            var index = Devices.IndexOf(existing);
            Devices[index] = config;
        }
        Save();
    }

    public void Remove(DeviceConfig config)
    {
        if (Devices.Remove(config)) Save();
    }
}
