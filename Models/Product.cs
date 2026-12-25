using System.ComponentModel.DataAnnotations;
using System.Collections.Generic; 


namespace IKAMark.Utils.Aggregations.Models;


public class Product
{ 

    [Key]
    public string Gtin { get; set; } = default!;
    public string? Name { get; set; }
    public byte Data72 { get; set; } = default!;

    public long ExpirationIntervalInMin { get; set; } = default!;
    public string? DateExpInDays { get; set; }
     
    public string? Capacity { get; set; }
    public string? CertificateDocument       { get; set; }
    public string? CertificateDocumentDate   { get; set; }
    public string? CertificateDocumentNumber { get; set; }

    public bool IsBlockedIntoTunover { get; set; }
    public string? TnvedCode    { get; set; }
    public string? OwnerInn     { get; set; }
    public string? ProducerInn  { get; set; }
    public string? FactoryInn   { get; set; }
    public int RecipeId         { get; set; } = -1;
    public string? TemplateName { get; set; }
    public int ProductUsageType { get; set; } = -1;

    public DataMatrixType DataMatrixType { get; set; } = DataMatrixType.Single; 
    public ProductGroupAlias ProductGroupByAlias { get; set; }

    /// <summary>
    /// Признак КИГУ / НАБОРА
    /// </summary>
    public bool IsInnerPack { get; set; }

    public int AggregationCodeType { get; set; }

    /// <summary>
    /// Привязанные данные о разрешительной документации 
    /// (возможен массив, но как массив пока нигде не используется)
    /// </summary>
    public string? CertificateDataBinding { get; set; }
 
    public List<string>? InnerGtins { get; set; }
}