using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rabbit_lib.HonestsignDTOs.dtos
{
    public class CloseOrderRequest
    {
  
        [NotNull]
        public string OrderId { get; set; }

        public string Gtin { get; set; }
    }
}
