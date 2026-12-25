using IKAMark.Utils.Aggregations.Data.Repositories;
using IKAMark.Utils.Aggregations.Models; 
using System.Collections.Generic;
using System.Threading.Tasks;
using System.ComponentModel;
using AutoMapper;
using System;
using System.Linq;


namespace IKAMark.Utils.Aggregations.Services;


public interface IProductService : INotifyPropertyChanged
{ 
    
    Task<IEnumerable<ProductsModel>> GetProductsAsync(DataMatrixType dataMatrixType); 
    Task<int> GetProductsCount();
}


public class ProductService : IProductService
{

    private readonly IProductRepository _products; 
    private readonly ILogService _log;
    private readonly IMapper _mapper;
     
    public event PropertyChangedEventHandler? PropertyChanged;
    
     
    public ProductService( 
        IProductRepository products,  
        ILogService log,
        IMapper mapper)
    {
        _mapper   = mapper;
        _products = products; 
        _log = log;
    }
    
    public async Task<int> GetProductsCount() => await _products.GetCountAsync();

    public async Task<IEnumerable<ProductsModel>> GetProductsAsync(DataMatrixType dataMatrixType) {

        try{
            var products = await _products.GetAllAsync(dataMatrixType);
            return _mapper.Map<ProductsModel[]>(products.ToArray());
        }
        catch(Exception ex)
        {
            return new List<ProductsModel>();
        }
    }

    private void NotifyAll()
    {
        //foreach (var name in new[] { nameof(IsAggregationActive), nameof(CurrentPartyName), nameof(ScannedCount), nameof(ClosedAggregationsCount) })
        //    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
     
}
