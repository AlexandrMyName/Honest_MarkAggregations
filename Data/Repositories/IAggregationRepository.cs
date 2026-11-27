using IKAMark.Utils.Aggregations.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.Data.Repositories;

/// <summary>Репозиторий агрегаций: единственная точка доступа к таблице "Aggregations".</summary>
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
