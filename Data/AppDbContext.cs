using IKAMark.Utils.Aggregations.Models;
using Microsoft.EntityFrameworkCore; 
using System.Threading.Tasks;
using System.Threading;
using System.Linq;
using System;
using IKAMark.Utils.Aggregations.Models.Aggregations;


namespace IKAMark.Utils.Aggregations.Data;


/// <summary>
/// Контекст доступа к БД. Схемой управляет другой проект —
/// здесь только маппинг на существующие таблицы, без миграций и EnsureCreated.
/// </summary>
public sealed class AppDbContext : DbContext
{

    public DbSet<Aggregation> Aggregations => Set<Aggregation>();
    public DbSet<Party> Parties => Set<Party>();
     

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    public override int SaveChanges()
    {
        Normalize();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        Normalize();
        return base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Инварианты перед записью:
    /// 1) InternalCodesCount всегда синхронен содержимому массива;
    /// 2) колонка "timestamp without time zone" не принимает DateTime с Kind=Local.
    /// </summary>
    private void Normalize()
    {
        foreach (var entry in ChangeTracker.Entries<Party>()
                   .Where(e => e.State is EntityState.Added or EntityState.Modified))
        {
            entry.Entity.DateCreate = DateTime.SpecifyKind(
                entry.Entity.DateCreate, DateTimeKind.Utc);
            entry.Entity.DateProduction = DateTime.SpecifyKind(
                entry.Entity.DateProduction, DateTimeKind.Utc);
        }
    }
}