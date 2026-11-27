using IKAMark.Utils.Aggregations.Models;
using Microsoft.Extensions.Configuration;
using System;

namespace IKAMark.Utils.Aggregations.Services;

public interface IAppConfiguration
{
    string DbConnectionString { get; }
    RabbitSettings Rabbit { get; }
}

public class AppConfiguration : IAppConfiguration
{
    private readonly IConfiguration _configuration;

    public AppConfiguration()
    {
        _configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appSettings.json", optional: true, reloadOnChange: true)
            .Build();
    }

    public string DbConnectionString =>
        _configuration.GetConnectionString("DefaultConnection") ?? "Server=localhost;Port=5432;Database=IKAMark;User Id=postgres;Password=123;";

    public RabbitSettings Rabbit =>
        _configuration.GetSection("Rabbit").Get<RabbitSettings>()
        ?? new RabbitSettings();
}
