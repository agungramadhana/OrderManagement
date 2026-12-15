using OrderManagement.Domain.Entities;
using OrderManagement.Shared.Enums;
using OrderManagement.Shared.Models.Orders;
using OrderManagement.Shared.Models.Paginated;

namespace OrderManagement.Application.Interfaces;

public interface IOrderRepository
{
    Task<OrderViewModel> GetOrderByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResult<OrderViewModel>> GetOrdersAsync(PagedOrderRequest request, CancellationToken cancellationToken = default);
    Task<Guid> CreateOrderAsync(Order order, CancellationToken cancellationToken = default);
    Task<Order?> GetOrderWithItemsAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task<int> TransitionStatusAsync(Guid orderId, OrderStatusEnum expectedStatus, OrderStatusEnum newStatus, CancellationToken cancellationToken = default);
    Task<IdempotencyRecords?> GetIdempotencyAsync(string endpoint, string key, CancellationToken cancellationToken = default);
    Task InsertIdempotencyAsync(IdempotencyRecords record, CancellationToken cancellationToken = default);
    Task CompleteIdempotencyAsync(string endpoint, string key, int statusCode, string responseBody, Guid orderId, CancellationToken cancellationToken = default);
}
