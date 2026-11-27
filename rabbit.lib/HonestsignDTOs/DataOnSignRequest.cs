using System.Collections.Generic; 
using System.Threading.Tasks;
using System.Linq;
using System.Text;
using System;


namespace rabbit_lib.HonestsignDTOs
{

    public class DataOnSignRequest
    {

        public string _stringOnSign { get; set; } 
        public Guid _operationID { get; set; } 
        public string SerialNumberCert { get; set; } 
        public int OptionType { get; set; } 
        public string? PathToCertificate { get; set; }
        public string? OmsConnection { get; set; }
         
    }

    public enum TcpOptionTypeD
    {

        None = 0,
        GetSignDataObj,
        GetSignDataAndToken,
        LoadCertificatesOnly,
    }
}
