using OrderManagement.Shared.Models.Orders;
using OrderManagement.Shared.Models.Paginated;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Application.Interfaces
{
    public interface IOrderRepository
    {
        Task<OrderViewModel> GetOrderByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<PagedResult<OrderViewModel>> GetOrdersAsync(PagedOrderRequest request, CancellationToken cancellationToken = default);
    }
}
