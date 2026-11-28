using IKAMark.Utils.Aggregations.Services;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;

namespace IKAMark.Utils.Aggregations.ViewModels;

/// <summary> Строка таблицы: внутренний код + родительская упаковка </summary>
public class ParentCodeEntry
{
    public string InternalCode { get; set; } = string.Empty;
    public string ParentCode { get; set; } = string.Empty;
}

public class ParentCodesViewModel : ReactiveObject
{
    public ObservableCollection<ParentCodeEntry> Entries { get; } = new();

    /// <summary>Число уникальных родительских упаковок.</summary>
    public int ParentCount => Entries
        .Select(e => e.ParentCode)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .Count();

    /// <summary>true — пользователь выбрал «Расформировать».</summary>
    public bool Confirmed { get; private set; }

    public ReactiveCommand<Unit, Unit> DisbandCommand { get; }
    public ReactiveCommand<Unit, Unit> CancelCommand { get; }

    /// <summary>Закрыть окно (вызывается видом).</summary>
    public event Action? RequestClose;

    public ParentCodesViewModel()  
    {
        DisbandCommand = ReactiveCommand.Create(() => { Confirmed = true; RequestClose?.Invoke(); });
        CancelCommand = ReactiveCommand.Create(() => RequestClose?.Invoke());
    }
}
