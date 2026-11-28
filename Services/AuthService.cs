using IKAMark.Utils.Aggregations.Data.Repositories;
using IKAMark.Utils.Aggregations.Models;  
using System.Threading.Tasks;
using System.Threading;


namespace IKAMark.Utils.Aggregations.Services;


public interface IAuthService
{
    User? CurrentUser { get; }

    /// <summary>Проверить логин/пароль и открыть сессию. false — неверные данные.</summary>
    Task<bool> LoginAsync(string login, string password, CancellationToken ct = default);

    void Logout();
}


public class AuthService : IAuthService
{

    private readonly IUserRepository _users;

    public AuthService(IUserRepository users) => _users = users;

    public User? CurrentUser { get; private set; }

    public async Task<bool> LoginAsync(string login, string password, CancellationToken ct = default)
    {

        var user = await _users.GetByLoginAsync(login.Trim(), ct);

        if (user is null) return false;

        // В Legacy пароли уже хранятся BCrypt-хешами — Verify работает со старыми записями
        if (!BCrypt.Net.BCrypt.Verify(password, user.Password))
            return false;

        CurrentUser = user;
        return true;
    }

    public void Logout() => CurrentUser = null;
}
