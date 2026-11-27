using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.Text;
using System;


namespace rabbit_lib.HonestsignDTOs.dtos.WithErrors
{

    public class ERROR_SendingPartyToCirculationResponse
    {

        public string? PartyID { get; set; } 
        public string? Reason { get; set; }

        public ERROR_SendingPartyToCirculationResponse(string partyID,  string reason)
        {
            PartyID = partyID; 
            Reason = reason;
        }
    }
}
