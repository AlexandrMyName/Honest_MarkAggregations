using System.Collections.Generic; 
using System.Threading.Tasks;
using System.Linq;
using System.Text;
using System;


namespace rabbit_lib.HonestsignDTOs
{

    public class DataOnSignResponse
    {

        public string SignedString { get; set; }
        public bool IsSucces { get; set; }
        public string Reason { get; set; }
        public Guid _operationID { get; set; } 
        public string SUZ_TOKEN { get; set; } 
        public string TRUE_API_TOKEN { get; set; } 
        public bool IsAuthentificate { get; set; }

    }
}
