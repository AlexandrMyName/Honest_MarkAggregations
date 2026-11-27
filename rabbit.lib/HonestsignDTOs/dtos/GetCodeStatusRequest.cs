 

namespace rabbit_lib.HonestsignDTOs.dtos;


public class GetCodeStatusRequest
{
    public string? Code { get; set; } 
    public bool IsNeedUpdateInDb { get; set; } 
    public string? PartyId { get; set; }

    public Guid ClientID { get; set; }
}


public class GetCodeStatusResponse
{

    public string? Code { get; set; } = null;
    public byte Status { get; set; }  
    public string? Error { get; set; } = null;

    public Guid ClientID { get; set; }
}
