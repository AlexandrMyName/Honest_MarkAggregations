using IKAMark.Utils.Aggregations.Data.Configurations;
using IKAMark.Utils.Aggregations.Models;
using Microsoft.EntityFrameworkCore; 


namespace IKAMark.Utils.Aggregations.Data;

/// <summary>
/// Контекст базы Users (отдельная БД, схема принадлежит legacy-системе).
/// Только маппинг на существующие таблицы: без миграций и EnsureCreated.
/// </summary>
public sealed class UsersDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();

    public UsersDbContext(DbContextOptions<UsersDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserConfiguration());
    }
}