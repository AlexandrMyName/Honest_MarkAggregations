using System.Collections.ObjectModel;
using System;


namespace IKAMark.Utils.Aggregations.Services;


public interface ILogService
{
    ObservableCollection<string> Logs { get; }
    void Info(string message);
    void Warn(string message);
    void Error(string message);
}

public class LogService : ILogService
{
    public ObservableCollection<string> Logs { get; } = new();

    public void Info(string message) => Add(message, "ℹ");
    public void Warn(string message) => Add(message, "⚠");
    public void Error(string message) => Add(message, "❌");

    private void Add(string message, string icon) =>
        Logs.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {icon} {message}");
}
