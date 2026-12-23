using IKAMark.Utils.Aggregations.Models.Aggregations;
using IKAMark.Utils.Aggregations.Services;
using IKAMark.Utils.Aggregations.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using System.Linq;
using System;


namespace IKAMark.Utils.Aggregations.Data.Repositories;


public interface IPartyRepository
{
    Task<Party> AddAsync(Party party);

    Task<bool> DeleteAsync(long id);
    Task UpdateAsync(Party party, CancellationToken ct = default);
    Task<IReadOnlyList<Party>> GetAllAsync(string? filter = null);
}


public class PartyRepository : IPartyRepository
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public PartyRepository(IDbContextFactory<AppDbContext> dbFactory) => _dbFactory = dbFactory;
    public async Task UpdateAsync(Party party, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        db.Parties.Update(party);
        await db.SaveChangesAsync(ct);
    }
    public async Task<bool> DeleteAsync(long id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        // Страховка: удаляем только партии, созданные этой программой
        var party = await db.Parties
            .FirstOrDefaultAsync(p => p.Id == id && p.StatusReason == PartyMarker.Source);

        if (party is null) return false;

        await using var tx = await db.Database.BeginTransactionAsync();

        // Агрегации партии — их PartyId строковый, FK в схеме нет, удаляем вручную
        await db.Set<Aggregation>()
            .Where(a => a.PartyId == id.ToString())
            .ExecuteDeleteAsync();

        db.Parties.Remove(party);
        await db.SaveChangesAsync();
        await tx.CommitAsync();

        return true;
    }

    public async Task<Party> AddAsync(Party party)
    {

        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            db.Parties.Add(party);
            await db.SaveChangesAsync();
            return party;
        }
        catch(Exception ex)
        {
            Console.Error.WriteLine($"PartyRepository.AddAsync: {ex.Message}");
            return null;
        } 
    }

    public async Task<IReadOnlyList<Party>> GetAllAsync(string? filter = null)
    {

        await using var db = await _dbFactory.CreateDbContextAsync();

        var query = db.Parties
            .AsNoTracking()
            .Where(p => p.StatusReason == PartyMarker.Source); // только наши

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var f = filter.Trim();
            query = query.Where(p =>
                p.Name.Contains(f) ||
                p.Id.ToString().Contains(f));
        }

        return await query.OrderByDescending(p => p.DateCreate).ToListAsync();
    }
}
