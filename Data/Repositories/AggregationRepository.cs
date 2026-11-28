using IKAMark.Utils.Aggregations.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks; 
using System.Threading;
using System.Linq;
using IKAMark.Utils.Aggregations.Models.Aggregations;


namespace IKAMark.Utils.Aggregations.Data.Repositories;


public interface IAggregationRepository
{
    Task<List<Aggregation>> GetAllAsync(CancellationToken ct = default);

    Task<List<Aggregation>> GetFilteredAsync(
        string? partyId = null,
        AggregationType? type = null,
        int? minInternalCodesCount = null,
        CancellationToken ct = default);

    Task<Aggregation?> GetByIdAsync(long id, CancellationToken ct = default);

    /// <summary>
    /// INSERT или UPDATE по первичному ключу (upsert) 
    /// </summary>
    /// <param name="aggregation"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task SaveAsync(Aggregation aggregation, CancellationToken ct = default);

    Task DeleteAsync(long id, CancellationToken ct = default);
}


public sealed class AggregationRepository(IDbContextFactory<AppDbContext> factory) : IAggregationRepository
{

    public async Task<List<Aggregation>> GetAllAsync(CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        return await db.Aggregations
            .AsNoTracking()
            .OrderByDescending(a => a.DateTimeCreate)
            .ToListAsync(ct);
    }

    public async Task<List<Aggregation>> GetFilteredAsync(
        string? partyId = null,
        AggregationType? type = null,
        int? minInternalCodesCount = null,
        CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);

        IQueryable<Aggregation> query = db.Aggregations.AsNoTracking();
         
        if (!string.IsNullOrWhiteSpace(partyId))
            query = query.Where(a => a.PartyId == partyId.Trim());

        if (type.HasValue)
            query = query.Where(a => a.Type == type.Value);

        if (minInternalCodesCount.HasValue)
            query = query.Where(a => a.InternalCodesCount >= minInternalCodesCount.Value);

        return await query
            .OrderByDescending(a => a.DateTimeCreate)
            .ToListAsync(ct);
    }

    public async Task<Aggregation?> GetByIdAsync(long id, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        return await db.Aggregations
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public async Task SaveAsync(Aggregation aggregation, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);

        var exists = await db.Aggregations.AnyAsync(a => a.Id == aggregation.Id, ct);
        if (exists)
            db.Aggregations.Update(aggregation);
        else
            db.Aggregations.Add(aggregation);

        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        await db.Aggregations
            .Where(a => a.Id == id)
            .ExecuteDeleteAsync(ct);
    }
}
