using IKAMark.Utils.Aggregations.Models;  
using System.Collections.Generic;
using AutoMapper;


namespace IKAMark.Utils.Aggregations.Mapping;
 

public class ProductsProfiler : Profile
{ 

    public ProductsProfiler(){ 
        
        CreateMap<Product, ProductsModel>()
               .ForMember(d => d.Gtin, o => o.MapFrom(s => s.Gtin))
               .ForMember(d => d.Name, o => o.MapFrom(s => s.Name)) 
               ; 
         

    }
}