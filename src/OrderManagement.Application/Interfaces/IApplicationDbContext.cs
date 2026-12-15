using OrderManagement.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Application
{
    public interface IApplicationDbContext
    {
        DbSet<T> Entity<T>() where T : class, IEntity;
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    }
}
