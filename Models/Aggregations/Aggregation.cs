using System.Collections.Generic;
using System;


namespace IKAMark.Utils.Aggregations.Models.Aggregations;

/// <summary>
/// Агрегация (группировка кодов маркировки) 
/// </summary>
public sealed class Aggregation
{
    public long Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public DateTime DateTimeCreate { get; set; } = DateTime.Now;
    public AggregationType Type { get; set; }
    public short Reserved { get; set; }
    public AggregationStatus Status { get; set; }
    public string? ExternalCode { get; set; }
    public List<string> InternalCodes { get; set; } = new();
    public int InternalCodesCount { get; set; }
    public string? VeterinaryAccompanyingDocument { get; set; }
    public string PartyId { get; set; } = string.Empty;
    public int? AggregationId { get; set; }
    public string? Reason { get; set; }
}

/// <summary>
///  Партия — контейнер агрегаций по одному товару/поставке 
/// </summary>
public class BatchInfo
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public List<AggregationRecord> Aggregations { get; set; } = new();

    /// Строка для списка в UI 
    public string Info => $"{Aggregations.Count} агрегаций · {CreatedAt:dd.MM.yyyy}";
}

/// <summary>
/// Закрытая агрегация: код короба + все вошедшие коды 
/// </summary>
public class AggregationRecord
{
    public string Sscc { get; set; } = "";
    public List<string> Codes { get; set; } = new();
    public DateTime ClosedAt { get; set; }
}

/// <summary>
/// Персистентные настройки агрегации 
/// </summary>
public class AggregationSettings
{
    public int MaxCodes { get; set; } = 100;
}

/// <summary>
/// DTO файла aggregations.json  
/// </summary>
public class AggregationStorage
{
    public AggregationSettings Settings { get; set; } = new();
    public List<BatchInfo> Batches { get; set; } = new();
}