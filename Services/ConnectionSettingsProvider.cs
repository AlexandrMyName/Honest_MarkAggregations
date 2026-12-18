using Microsoft.Extensions.Configuration;
using IKAMark.Utils.Aggregations.Models;
using System.Text.Json;
using System.IO;
using Npgsql;
using System;


namespace IKAMark.Utils.Aggregations.Services;


public interface IConnectionSettingsProvider
{

    ConnectionSettings Current { get; }
    void Save();
     
    string BuildMainDbConnectionString(IConfiguration configuration);

    /// <summary>
    /// Базовый адрес HonestSignService 
    /// </summary>
    /// <returns></returns>
    Uri BuildHonestSignBaseAddress();
    
    /// <summary>
    /// Базовый адрес сервиса HonestSign (без завершающего слэша) 
    /// </summary>
    /// <param name="configuration"></param>
    /// <returns></returns>
    string BuildHonestSignBaseUrl(IConfiguration configuration); 
}

public class ConnectionSettingsProvider : IConnectionSettingsProvider
{
    private static readonly string FilePath =
        Path.Combine(AppContext.BaseDirectory, "Configs", "connections.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public ConnectionSettings Current { get; private set; }

    public ConnectionSettingsProvider()
    {
        Current = Load();
    }

    public string BuildHonestSignBaseUrl(IConfiguration configuration)
    {
        var url = configuration["HonestSign:BaseUrl"];

        if (string.IsNullOrWhiteSpace(url))
            return "http://localhost:5085";   // дефолт, если секции нет

        return url.TrimEnd('/');
    }

    private ConnectionSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var loaded = JsonSerializer.Deserialize<ConnectionSettings>(
                    File.ReadAllText(FilePath));
                if (loaded is not null) return loaded;
            }
        }
        catch { /* битый файл — работаем с дефолтами */ }

        return new ConnectionSettings();
    }

    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, JsonOptions));
    }

    public string BuildMainDbConnectionString(IConfiguration configuration)
    {
        var baseString = configuration.GetConnectionString("MainDb")
            ?? throw new InvalidOperationException("Не задана строка MainDb в appsettings.json");

        var builder = new NpgsqlConnectionStringBuilder(baseString)
        {
            Host = Current.DatabaseHost,
            Port = Current.DatabasePort,
            Database = Current.DatabaseName,
            Timeout  = 3,   // сек: как быстро сдаться, если хост недоступен
        };

        return builder.ConnectionString;
    }

    public Uri BuildHonestSignBaseAddress()
    {
        var scheme = Current.HonestSignUseHttps ? "https" : "http";
        return new Uri($"{scheme}://{Current.HonestSignHost}:{Current.HonestSignPort}/");
    }
}
