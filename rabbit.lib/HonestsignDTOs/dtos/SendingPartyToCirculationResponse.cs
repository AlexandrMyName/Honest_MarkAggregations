using System.Diagnostics.CodeAnalysis;


namespace rabbit_lib.HonestsignDTOs.dtos
{

    public class SendingPartyToCirculationResponse
    {

        [NotNull]
        public string PartyId { get; set; } 

        public string Comment { get; set; }
    }
}
