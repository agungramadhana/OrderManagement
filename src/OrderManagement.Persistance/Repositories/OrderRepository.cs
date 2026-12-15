using Microsoft.EntityFrameworkCore;
using OrderManagement.Application;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using OrderManagement.Application.Exceptions;
using OrderManagement.Persistance.Extensions;
using OrderManagement.Shared.Enums;
using OrderManagement.Shared.Models.Orders;
using OrderManagement.Shared.Models.Paginated;

namespace OrderManagement.Persistance.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly IApplicationDbContext _dbContext;

    public OrderRepository(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<OrderViewModel> GetOrderByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await _dbContext.Entity<Order>()
            .AsNoTracking()
            .Include(x => x.OrderItems.Where(i => !i.IsDeleted))
                .ThenInclude(x => x.Product)
            .Where(x => x.Id == id && !x.IsDeleted)
            .Select(x => new OrderViewModel
            {
                Id = x.Id,
                CustomerId = x.CustomerId,
                ShippingAddress = x.ShippingAddress,
                TotalAmount = x.TotalAmount,
                Status = x.Status,
                CreatedDate = x.CreatedAt,
                OrderItems = x.OrderItems.Select(item => new OrderItemsViewModel
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                }).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (order is null)
            throw new NotFoundException("Order tidak ditemukan.");

        return order;
    }

    public async Task<PagedResult<OrderViewModel>> GetOrdersAsync(PagedOrderRequest request, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Entity<Order>()
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .AsQueryable();

        if (request.Status is not null)
            query = query.Where(x => x.Status == request.Status);

        if (request.customerId is not null)
            query = query.Where(x => x.CustomerId == request.customerId);

        if (request.StartDate is not null)
            query = query.Where(x => x.CreatedAt >= request.StartDate);

        if (request.EndDate is not null)
            query = query.Where(x => x.CreatedAt <= request.EndDate);

        return await query
            .Select(x => new OrderViewModel
            {
                Id = x.Id,
                CustomerId = x.CustomerId,
                ShippingAddress = x.ShippingAddress,
                TotalAmount = x.TotalAmount,
                Status = x.Status,
                CreatedDate = x.CreatedAt
            })
            .OrderByDescending(x => x.CreatedDate)
            .ThenBy(x => x.Id)
            .ToPagedResultAsync(request.Page, request.Size, cancellationToken);
    }

    public async Task<Guid> CreateOrderAsync(Order order, CancellationToken cancellationToken = default)
    {
        await _dbContext.Entity<Order>().AddAsync(order, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return order.Id;
    }

    public async Task<Order?> GetOrderWithItemsAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Entity<Order>()
            .AsNoTracking()
            .Include(x => x.OrderItems.Where(i => !i.IsDeleted))
            .FirstOrDefaultAsync(x => x.Id == orderId && !x.IsDeleted, cancellationToken);
    }

    public async Task<int> TransitionStatusAsync(Guid orderId, OrderStatusEnum expectedStatus, OrderStatusEnum newStatus, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Entity<Order>()
            .Where(x => x.Id == orderId && x.Status == expectedStatus && !x.IsDeleted)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Status, newStatus)
                .SetProperty(x => x.UpdatedBy, Guid.Empty.ToString())
                .SetProperty(x => x.UpdatedAt, DateTime.UtcNow),
                cancellationToken);
    }

    public async Task<IdempotencyRecords?> GetIdempotencyAsync(string endpoint, string key, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Entity<IdempotencyRecords>()
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Endpoint == endpoint && r.Key == key, cancellationToken);
    }

    public async Task InsertIdempotencyAsync(IdempotencyRecords record, CancellationToken cancellationToken = default)
    {
        await _dbContext.Entity<IdempotencyRecords>().AddAsync(record, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task CompleteIdempotencyAsync(
        string endpoint,
        string key,
        int statusCode,
        string responseBody,
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.Entity<IdempotencyRecords>()
            .Where(r => r.Endpoint == endpoint && r.Key == key)
            .ExecuteUpdateAsync(s => s
                .SetProperty(r => r.Status, StatusEnum.Completed)
                .SetProperty(r => r.ResponseStatusCode, statusCode)
                .SetProperty(r => r.ResponseBody, responseBody)
                .SetProperty(r => r.OrderId, orderId),
            cancellationToken);
    }
}
