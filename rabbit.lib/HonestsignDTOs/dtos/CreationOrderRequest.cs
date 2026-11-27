using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using static rabbit_lib.HonestsignDTOs.dtos.suzDatas.Order;


namespace rabbit_lib.HonestsignDTOs.dtos
{

    public class CreationOrderRequest
    {
        [NotNull]
        public string  PartyId { get; set; }
        [NotNull]
        public string OrderCreateDto{ get; set; } 
        [NotNull]
        public string Gtin { get; set; }
         
    } 
}
