using IKAMark.Utils.Aggregations.Models;
using Microsoft.EntityFrameworkCore; 
using System.Collections.Generic; 
using System.Threading.Tasks; 
using System.Linq; 
using System;


namespace IKAMark.Utils.Aggregations.Data.Repositories;


public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(DataMatrixType typeOfProduct); 
    Task<int> GetCountAsync(); 
}


public class ProductRepository : IProductRepository
{

    private readonly IDbContextFactory<AppDbContext> _dbFactory; 
    public ProductRepository(IDbContextFactory<AppDbContext> dbFactory) => _dbFactory = dbFactory;


    public async Task<int> GetCountAsync()
    { 
        await using var db = await _dbFactory.CreateDbContextAsync();
        var query = db.Products.AsNoTracking();
        query     = query.Where(p => p.DataMatrixType ==  DataMatrixType.Set || p.DataMatrixType == DataMatrixType.Group);
        return await query.CountAsync();
    }
    

    public async Task<IReadOnlyList<Product>> GetAllAsync(DataMatrixType typeOfProduct = DataMatrixType.Group)
    {

        if (typeOfProduct == DataMatrixType.Single){ 
            throw new InvalidOperationException("typeOfProduct == DataMatrixType.Single"); 
        }
        
        await using var db = await _dbFactory.CreateDbContextAsync();

        var query = db.Products.AsNoTracking();
        query     = query.Where(p => p.DataMatrixType == typeOfProduct); 

        return await query.ToListAsync();
    } 
}