using IKAMark.Utils.Aggregations.Models;
using Microsoft.EntityFrameworkCore; 
using System.Collections.Generic; 
using System.Threading.Tasks;
using System;


namespace IKAMark.Utils.Aggregations.Data.Repositories;


public interface ISSCCRepository
{
    /// <summary>
    /// Резервирует свободные SSCC-коды заданного типа под партию (статус → OnPrinter) 
    /// </summary>
    /// <param name="party"></param>
    /// <param name="type"></param>
    /// <param name="count"></param>
    /// <returns></returns>
    Task<IReadOnlyList<SSCC>> ReserveAsync(string partyId, AggregationType type, int count);

    /// <summary>
    ///  Сколько свободных кодов типа осталось в пуле 
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    Task<int> CountFreeAsync(AggregationType type);

    /// <summary>
    /// Удалить SSCC по коду 
    /// </summary>
    /// <param name="code"></param>
    /// <returns></returns>
    Task<bool> DeleteAsync(string code);


    Task<SSCC?> GetByCodeAsync(string code);


}


internal class SsccRepository : ISSCCRepository
{

    private readonly IDbContextFactory<AppDbContext> _dbFactory; 
    public SsccRepository(IDbContextFactory<AppDbContext> dbFactory) => _dbFactory = dbFactory;


    public async Task<SSCC?> GetByCodeAsync(string code)
    { 

        await using var db = await _dbFactory.CreateDbContextAsync();

        var entity = await db.SSCCs.FirstOrDefaultAsync(s => s.Code == code);
        if (entity is null) return null;
        return entity; 
    }

    public async Task<IReadOnlyList<SSCC>> ReserveAsync(string partyId, AggregationType type, int count)
    {

        if (count <= 0) return Array.Empty<SSCC>();

        await using var db = await _dbFactory.CreateDbContextAsync();
        await using var tx = await db.Database.BeginTransactionAsync();

        try
        {
            // FOR UPDATE SKIP LOCKED 
            var taken = await db.SSCCs
                .FromSqlRaw(
                    @"SELECT * FROM ""SSCCs""
                      WHERE ""Status"" = @p0 AND ""Type"" = @p1
                        AND (""PartyId"" IS NULL OR ""PartyId"" = @p2)
                      LIMIT @p3
                      FOR UPDATE SKIP LOCKED",
                    (int)SSCCStatus.Free,
                    (int)type,
                    "-1",
                    count)
                .ToListAsync();


            if (taken.Count == 0)
            {
                await  tx.CommitAsync();
                return Array.Empty<SSCC>();
            }

            foreach (var s in taken)
            {
                s.Status = SSCCStatus.OnPrinter;
                s.PartyId = partyId;
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return taken;
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            Console.Error.WriteLine($"SsccRepository.ReserveAsync: {ex.Message}");
            throw;  
        }
    }

    public async Task<int> CountFreeAsync(AggregationType type)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.SSCCs
            .CountAsync(s => s.Status == SSCCStatus.Free && s.Type == type && s.PartyId == "-1");
    }

    public async Task<bool> DeleteAsync(string code)
    {
        if (string.IsNullOrEmpty(code)) return false;

        await using var db = await _dbFactory.CreateDbContextAsync();

        var entity = await db.SSCCs.FirstOrDefaultAsync(s => s.Code == code);
        if (entity is null) return false;

        db.SSCCs.Remove(entity);
        await db.SaveChangesAsync();
        return true;
    }
}
