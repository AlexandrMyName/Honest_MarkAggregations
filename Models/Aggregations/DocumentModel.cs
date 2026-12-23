using IKAMark.Utils.Aggregations.Models.Aggregations;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json.Serialization;

namespace IKAMark.Utils.Aggregations.Models;


public class DocumentModel : ReactiveObject
{

    public Guid Id { get; set; } = Guid.NewGuid();

    private string _name = "";
    public string Name { get => _name; set => this.RaiseAndSetIfChanged(ref _name, value); }

    private bool _isExpanded;
    public bool IsExpanded { get => _isExpanded; set => this.RaiseAndSetIfChanged(ref _isExpanded, value); }

    private string? _parentCode;
    public string? ParentCode { get => _parentCode; set => this.RaiseAndSetIfChanged(ref _parentCode, value); }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
     
    public ObservableCollection<CodeInfoModel> Codes { get; set; } = new();

    [JsonIgnore] public int TotalCount => Codes.Count;
    [JsonIgnore] public int DisbandedCount => Codes.Count(c => c.Status == "Расформирован");
    [JsonIgnore] public string Summary => $"{TotalCount} кодов";

    public void Refresh()
    {
        this.RaisePropertyChanged(nameof(TotalCount));
        this.RaisePropertyChanged(nameof(DisbandedCount));
        this.RaisePropertyChanged(nameof(Summary));
    }
}
