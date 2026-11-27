

namespace rabbit_lib.HonestsignDTOs.dtos
{

    public class RegisterClientRequest
    {

        public string _X_REGISTRATION_KEY { get; set; } 
        public string OMS_ID { get; set; } 
        public string CONNECTION_NAME { get; set; } 
        public string CONNECTION_ADDRESS { get; set; }  
    }
}
