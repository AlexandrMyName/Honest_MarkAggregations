using IKAMark.Utils.Aggregations.Models; 
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Threading;


namespace IKAMark.Utils.Aggregations.Data.Repositories;


public interface IUserRepository
{
    Task<User?> GetByLoginAsync(string login, CancellationToken ct = default);
}


public class UserRepository : IUserRepository
{
    private readonly IDbContextFactory<UsersDbContext> _factory;

    public UserRepository(IDbContextFactory<UsersDbContext> factory) => _factory = factory;

    public async Task<User?> GetByLoginAsync(string login, CancellationToken ct = default)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);

        return await db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Login == login, ct);
    }
}