using IKAMark.Utils.Aggregations.Models;
using IKAMark.Utils.Aggregations.Models.Aggregations;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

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

    /// <summary>Незакрытый (Meeting) короб конкретной партии.</summary>
    Task<Aggregation?> GetMeetingByPartyAsync(string partyId, CancellationToken ct = default);

    /// <summary>Любая агрегация (Meeting или Complited), содержащая указанный код.</summary>
    Task<Aggregation?> FindAggregationByCodeAsync(string code, CancellationToken ct = default);

    /// <summary>INSERT (Id выдаёт БД) либо точечный UPDATE по существующему Id.</summary>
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

    public async Task<Aggregation?> GetMeetingByPartyAsync(string partyId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        // Фильтр «не закрыт», а не «== Meeting»: устойчив к любому значению enum Meeting.
        return await db.Aggregations
            .AsNoTracking()
            .Where(a => a.PartyId == partyId && a.Status != AggregationStatus.Complited)
            .OrderByDescending(a => a.DateTimeCreate)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<Aggregation?> FindAggregationByCodeAsync(string code, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        // Npgsql транслирует Contains(string) по массиву в SQL = ANY(...)
        return await db.Aggregations
            .AsNoTracking()
            .Where(a => a.InternalCodes != null && a.InternalCodes.Contains(code))
            .FirstOrDefaultAsync(ct);
    }

    public async Task SaveAsync(Aggregation aggregation, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);

        if (aggregation.Id > 0)
        {
            // Существующая строка: точечный UPDATE конкретных колонок.
            // Никакого db.Update() на detached-объекте (он и ронял 23505/затирал поля),
            // никакого INSERT с чужим Code, PK не трогаем.
            await db.Aggregations
                .Where(a => a.Id == aggregation.Id)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(a => a.Code, aggregation.Code)
                    .SetProperty(a => a.DateTimeCreate, aggregation.DateTimeCreate)
                    .SetProperty(a => a.Type, aggregation.Type)
                    .SetProperty(a => a.Status, aggregation.Status)
                    .SetProperty(a => a.InternalCodes, aggregation.InternalCodes)
                    .SetProperty(a => a.InternalCodesCount, aggregation.InternalCodesCount)
                    .SetProperty(a => a.PartyId, aggregation.PartyId), ct);
        }
        else
        {
            // Новая строка: Id отдаём генератору БД (identity) — EF подставит его из RETURNING.
            db.Aggregations.Add(aggregation);
            await db.SaveChangesAsync(ct);
        }
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        await db.Aggregations
            .Where(a => a.Id == id)
            .ExecuteDeleteAsync(ct);
    }
}