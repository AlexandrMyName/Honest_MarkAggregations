using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rabbit_lib.HonestsignDTOs.dtos.WithErrors
{
    public class ERROR_GettingCodes_Response
    {

        public string? PartyID { get; set; }

        public string? Gtin { get; set; }

        public string? Reason { get; set; }

        public ERROR_GettingCodes_Response(string partyID, string  gtin, string reason)
        {
            PartyID = partyID;
            Gtin = gtin;
            Reason = reason;
        }
    }
}
