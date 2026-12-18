using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System; 


namespace IKAMark.Utils.Aggregations.Models;


public class Party
{

    [Key] public long Id { get; set; }
    public string? GroupCodeForAnalizes { get; set; }
    
    public string? AggregationCisesType { get; set; }
    public PartyType PartyType { get; set; }
    public string Name { get; set; } = default!;
    public string? ParentParty { get; set; }
    public string FileName { get; set; } = default!;
    public DateTime DateCreate { get; set; }
    public DateTime DateProduction { get; set; }

    public int DayExp { get; set; } = -1;
    public int MonthExp { get; set; } = -1;
    public int YearExp { get; set; } = -1;
    public long ExpInterval { get; set; } = -1;

    public int RequiedDataMatrixCount { get; set; }
    public int FactDataMatrixCount    { get; set; }
    public string? OrderId { get; set; }
    public Reservation Reserved { get; set; } = default!;
    public PartyStatus Status { get; set; }
    public SSCCPartyBinding SSCC_Binding { get; set; }
    public string Gtin { get; set; } = default!;
    public string? VeterinaryAccompanyingDocument { get; set; }

    /// <summary>
    /// Требуемое кол-во кодов коробок
    /// </summary>
    public int? RequiedBoxCount { get; set; }
    public int? RequiedPalletCount { get; set; } 
    public bool IsLinkedParty     { get; set; } 
    public bool IsReservationProcessing { get; set; } 
    public string? StatusReason   { get; set; } 
    public string? TradeNumber    { get; set; } 
    public int LocalAggregationId { get; set; }

    public string? ProductWeight_global { get; set; } = null;
    public string? ProductLength_global { get; set; } = null;
    public string? ProductValue_global { get; set; }  = null; 
}

 