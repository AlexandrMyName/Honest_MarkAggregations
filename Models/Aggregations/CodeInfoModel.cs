using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.Text;


namespace IKAMark.Utils.Aggregations.Models.Aggregations;


public class CodeInfoModel
{
 
    public string? Status { get; set; } 
    public string? Code { get; set; } 
    public string? Parent { get; set; }
    

    /// <summary>
    /// Объем 
    /// </summary>
    public string? Capacity { get; set; }


    /// <summary>
    /// Счётчик проданного и возвращённого товара участниками оборота товаров
    /// </summary>
    public string? SoldCount { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public string? ManufacturerSerialNumber { get; set; }
    public string? ExpirationDate { get; set; }
    public string? EliminationReasonOther { get; set; }
    public string? ExpName { get; set; }
    public string? ExpNum { get; set; }
    public string? FtsDecisionCode { get; set; }
    public string? IntroducedDate { get; set; }
    public string? MaxRetailPrice { get; set; }
    public string? NextCis { get; set; }
    public string? PrevCis { get; set; }
    public string? ProductLengthMm { get; set; }
    public string? TurnoverType { get; set; }
    public string? RetType { get; set; }
    public string? RemainsImport { get; set; }
    public string? ProductWeightGr { get; set; }
    public string? PrVetDocument { get; set; }
    public string? QuantityInPack { get; set; } 
}
