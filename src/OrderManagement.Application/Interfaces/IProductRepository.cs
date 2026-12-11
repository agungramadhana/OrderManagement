using OrderManagement.Shared.Models.Products;

namespace OrderManagement.Application.Interfaces
{
    public interface IProductRepository
    {
        Task<List<ProductViewModel>> GetAllProductAsync(CancellationToken cancellationToken = default);
        Task<int> DeductProductStockAsync(Guid productId, int quantity, CancellationToken cancellationToken = default);
        
    }
}
