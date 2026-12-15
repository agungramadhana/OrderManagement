using OrderManagement.Domain.Entities;
using OrderManagement.Shared.Models.Products;

namespace OrderManagement.Application.Interfaces;

public interface IProductRepository
{
    Task<List<ProductViewModel>> GetAllProductAsync(CancellationToken cancellationToken = default);
    Task<List<Product>> GetProductsByIdsAsync(List<Guid> productIds, CancellationToken cancellationToken = default);
    Task<int> DeductProductStockAsync(Guid productId, int quantity, CancellationToken cancellationToken = default);
    Task AddStockAsync(Guid productId, int quantity, CancellationToken cancellationToken = default);
}
