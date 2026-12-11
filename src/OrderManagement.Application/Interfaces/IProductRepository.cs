using OrderManagement.Shared.Models.Products;

namespace OrderManagement.Application.Interfaces
{
    public interface IProductRepository
    {
        Task<List<ProductViewModel>> GetProductAsync(CancellationToken cancellationToken = default);
    }
}
