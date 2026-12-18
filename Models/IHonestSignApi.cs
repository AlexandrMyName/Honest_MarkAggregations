using System.Collections.Generic; 
using System.Threading.Tasks;
using Refit;


namespace IKAMark.Utils.Aggregations.Models;


public interface IHonestSignApi
{
    [Post("/api/parties/check")]
    Task<CheckPartyResponse> CheckParty([Body] CheckPartyRequest request);

    [Post("/api/parties/send")]
    Task<SendPartyResponse> SendParty([Body] SendPartyRequest request);

    [Post("/api/codes/parents")]
    Task<ParentCodesResponse> GetParentCodes([Body] ParentCodesRequest request);

    [Post("/api/aggregations/disband")]
    Task<DisbandResponse> DisbandAggregations([Body] DisbandRequest request);

    [Post("/cises-info")]
    Task<List<CisesInfoResultDto>> GetCisesInfo([Body] CisesInfoRequestDto request); 
}


public class CheckPartyRequest
{
    public string PartyId { get; set; } = string.Empty;
    public List<AggregationApiDto> Aggregations { get; set; } = new();
}


public class SendPartyRequest
{
    public string PartyId { get; set; } = string.Empty;
    public string Gtin { get; set; } = string.Empty;
    public string? Name { get; set; }
    public List<AggregationApiDto> Aggregations { get; set; } = new();
}


public class AggregationApiDto
{
    public string Code { get; set; } = string.Empty;
    public List<string> InternalCodes { get; set; } = new();
}

public class CheckPartyResponse
{
    public bool CanSend { get; set; }
    public List<string> Errors { get; set; } = new();
}

public class SendPartyResponse
{
    public string Status { get; set; } = string.Empty;
    public string PartyId { get; set; } = string.Empty;
    public int Accepted { get; set; }
    public List<string> Errors { get; set; } = new();
}

public class ParentCodesRequest
{
    public List<string> Codes { get; set; } = new();
}

 
public class ParentCodesResponse
{
    public Dictionary<string, string> Parents { get; set; } = new();
}

public class DisbandRequest
{
    public List<string> ParentCodes { get; set; } = new();
}

public class DisbandResponse
{
    public string Status { get; set; } = string.Empty;
    public int Disbanded { get; set; }
    public List<string> Errors { get; set; } = new();
}


public class CisesInfoRequestDto
{
    public List<string> Codes { get; set; } = new();
}

public class CisesInfoResultDto
{
    public CisesInfoResultCis? result { get; set; }
}

public class CisesInfoResultCis
{
    public string? cis { get; set; }
    public string? status { get; set; }
    public string? extendedPackageType { get; set; }
    public string? parent { get; set; }
}

