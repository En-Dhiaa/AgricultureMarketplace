using Microsoft.EntityFrameworkCore;

using AgricultureMarketplace.Domain.Common;

using AgricultureMarketplace.Domain.Entities;

using System.Reflection;

namespace AgricultureMarketplace.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }

    public DbSet<Product> Products { get; set; }

    public DbSet<ProductImage> ProductImages { get; set; }

    public DbSet<Conversation> Conversations { get; set; }

    public DbSet<Message> Messages { get; set; }

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity)
                .IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(AppDbContext)
                    .GetMethod(
                        nameof(SetSoftDeleteFilter),
                        BindingFlags.NonPublic |
                        BindingFlags.Static
                    )
                    ?.MakeGenericMethod(entityType.ClrType);

                method?.Invoke(null, new object[]
                {
                    modelBuilder
                });
            }
        }
    }

    private static void SetSoftDeleteFilter<TEntity>(
        ModelBuilder builder)
        where TEntity : BaseEntity
    {
        builder.Entity<TEntity>()
            .HasQueryFilter(x => !x.IsDeleted);
    }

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

                    break;

                case EntityState.Modified:

                    entry.Entity.UpdatedAt =
                        DateTime.UtcNow;

                    break;

                case EntityState.Deleted:

                    entry.State =
                        EntityState.Modified;

                    entry.Entity.IsDeleted = true;

                    entry.Entity.DeletedAt =
                        DateTime.UtcNow;

                    break;
            }
        }

        return await base.SaveChangesAsync(
            cancellationToken
        );
    }
}