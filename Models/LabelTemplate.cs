using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace IKAMark.Utils.Aggregations.Models;

/// <summary>Шаблон этикетки: команды принтера с плейсхолдерами. Принтер назначается оператором в момент работы.</summary>
public class LabelTemplate : INotifyPropertyChanged
{
    private string _name = "";
    private string _content = "";

    public long Id { get; set; }

    public string Name
    {
        get => _name;
        set => Set(ref _name, value);
    }

    public string Content
    {
        get => _content;
        set => Set(ref _content, value);
    }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Подставить значения в плейсхолдеры шаблона и вернуть готовые команды принтера.
    /// </summary>
    public string Apply(string code, string firstLine = "", string secondLine = "", string date = "")
    {
        var d = date.Length > 0 ? date : DateTime.Now.ToString("dd.MM.yyyy HH:mm");

        return Content
            .Replace("_code_", code ?? "")
            .Replace("_first_", firstLine ?? "")
            .Replace("_second_", secondLine ?? "")
            .Replace("_date_", d);
    }
     
    private void Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
