using System.Collections.Generic; 
using System.Threading.Tasks;
using System.Linq;
using System.Text;
using System;


namespace rabbit_lib.HonestsignDTOs.dtos
{

    public class RegisterClientResponse
    {

        public bool IsSuccess { get; set; } 
        public string Reason { get; set; } 
        public string OMS_CONNECTION { get; set; }
    }
}
