using Microsoft.EntityFrameworkCore;
using OrderManagement.Application;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using OrderManagement.Shared.Models.Products;

namespace OrderManagement.Persistance.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly IApplicationDbContext _dbContext;

    public ProductRepository(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Product>> GetProductsByIdsAsync(List<Guid> productIds, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Entity<Product>()
            .AsNoTracking()
            .Where(x => productIds.Contains(x.Id) && !x.IsDeleted)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ProductViewModel>> GetAllProductAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Entity<Product>()
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .Select(x => new ProductViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Price = x.Price,
                StockQuantity = x.StockQuantity
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<int> DeductProductStockAsync(Guid productId, int quantity, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Entity<Product>()
            .Where(p => p.Id == productId && p.StockQuantity >= quantity && !p.IsDeleted)
            .ExecuteUpdateAsync(
                s => s.SetProperty(p => p.StockQuantity, p => p.StockQuantity - quantity),
                cancellationToken);
    }

    public async Task AddStockAsync(Guid productId, int quantity, CancellationToken cancellationToken = default)
    {
        await _dbContext.Entity<Product>()
            .Where(p => p.Id == productId && !p.IsDeleted)
            .ExecuteUpdateAsync(
                s => s.SetProperty(p => p.StockQuantity, p => p.StockQuantity + quantity),
                cancellationToken);
    }
}
