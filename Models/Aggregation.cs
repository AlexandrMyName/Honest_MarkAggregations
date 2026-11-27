using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace IKAMark.Utils.Aggregations.Models;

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

public enum AggregationType : short
{
    [Description("Не задан")] None = 0,
    [Description("Контейнер")] Container = 1,
    [Description("Паллет")] Pallet = 2,
    [Description("Коробка")] Box = 3,
    [Description("Код маркировки")] DataMatrix = 4,
    [Description("Групповая упаковка")] Group = 5,
    [Description("Набор")] Set = 6,
    [Description("Таможенный код")] ATK = 7,
}

public enum AggregationStatus : short
{
    Активна = 0,
    Архивирована = 1,
    Ошибка = 2
}
