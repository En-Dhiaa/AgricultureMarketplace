
using Microsoft.EntityFrameworkCore;
using AgricultureMarketplace.Domain.Entities;
using AgricultureMarketplace.Application.Interfaces;
using AgricultureMarketplace.Domain.Common;

namespace AgricultureMarketplace.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(
     DbContextOptions<AppDbContext> options,
     ICurrentUserService currentUser)
     : base(options)
    {
        _currentUser = currentUser;
    }
    private readonly ICurrentUserService _currentUser;
    public DbSet<User> Users => Set<User>();

    //------------------------- يخفي المحذوف تلقائيًا

    private static void SetGlobalQueryFilter<TEntity>(
    ModelBuilder builder)
    where TEntity : BaseEntity
    {
        builder.Entity<TEntity>()
            .HasQueryFilter(x => !x.IsDeleted);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(Domain.Common.BaseEntity)
                .IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(AppDbContext)
                    .GetMethod(nameof(SetGlobalQueryFilter),
                        System.Reflection.BindingFlags.NonPublic |
                        System.Reflection.BindingFlags.Static)!
                    .MakeGenericMethod(entityType.ClrType);

                method.Invoke(null, new object[] { modelBuilder });
            }
        }
    }
    //---------------------------------
    public override async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker
            .Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:

                    entry.Entity.CreatedAt =
                        DateTime.UtcNow;

                    entry.Entity.CreatedBy =
                        _currentUser.UserId;

                    break;

                case EntityState.Modified:

                    entry.Entity.UpdatedAt =
                        DateTime.UtcNow;

                    entry.Entity.UpdatedBy =
                        _currentUser.UserId;

                    break;

                case EntityState.Deleted:

                    entry.State = EntityState.Modified;

                    entry.Entity.IsDeleted = true;

                    entry.Entity.DeletedAt =
                        DateTime.UtcNow;

                    entry.Entity.DeletedBy =
                        _currentUser.UserId;

                    break;
            }
        }

        return await base.SaveChangesAsync(
            cancellationToken
        );
    }
}
