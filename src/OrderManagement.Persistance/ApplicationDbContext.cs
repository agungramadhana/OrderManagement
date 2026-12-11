using OrderManagement.Application;
using OrderManagement.Domain;
using OrderManagement.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Persistance
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BaseEntity).Assembly);
        }

        public DbSet<T> Entity<T>() where T : class, IEntity
        {
            return Set<T>();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedBy ??= Guid.Empty.ToString();
                    entry.Entity.CreatedAt = DateTime.UtcNow.Date;
                }

                if (entry.State == EntityState.Modified || entry.State == EntityState.Deleted)
                {
                    entry.Entity.UpdatedBy = Guid.Empty.ToString();
                    entry.Entity.UpdatedAt = DateTime.UtcNow.Date;

                    if (entry.State == EntityState.Deleted)
                    {
                        entry.Entity.IsDeleted = true;
                    }
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
