using System.ComponentModel.DataAnnotations; 


namespace IKAMark.Utils.Aggregations.Models;


public class SSCC
{  

    [Key]
    public string Code { get; set; } = default!;

    /// <summary>
    /// Статус
    /// </summary>
    public SSCCStatus Status { get; set; }

    /// <summary>
    /// Тип
    /// </summary>
    public AggregationType Type { get; set; }

    /// <summary>
    /// Номер зарезервированной партии
    /// </summary>
    public string? PartyId { get; set; } 
    
}