using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OrderManagement.Application;
using OrderManagement.Application.Exceptions;
using OrderManagement.Application.Interfaces;
using OrderManagement.Shared.Enums;
using DomainOrder = OrderManagement.Domain.Entities.Order;

namespace OrderManagement.Application.Features.Order.Commands.UpdateStatus;

public class UpdateOrderStatusCommandHandler(
    IApplicationDbContext dbContext,
    IProductRepository productRepository,
    ILogger<UpdateOrderStatusCommandHandler> logger
) : IRequestHandler<UpdateOrderStatusCommand>
{
    private static readonly Dictionary<OrderStatusEnum, OrderStatusEnum[]> _allowedTransitions = new()
    {
        [OrderStatusEnum.Pending]   = [OrderStatusEnum.Confirmed, OrderStatusEnum.Cancelled],
        [OrderStatusEnum.Confirmed] = [OrderStatusEnum.Shipped,   OrderStatusEnum.Cancelled],
        [OrderStatusEnum.Shipped]   = [OrderStatusEnum.Delivered],
        [OrderStatusEnum.Delivered] = [],
        [OrderStatusEnum.Cancelled] = []
    };

    public async Task Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await dbContext.Entity<DomainOrder>()
            .Include(o => o.OrderItems.Where(i => !i.IsDeleted))
            .FirstOrDefaultAsync(o => o.Id == request.orderId && !o.IsDeleted, cancellationToken);

        if (order is null)
            throw new NotFoundException("Order not found.");

        if (!_allowedTransitions.TryGetValue(order.Status, out var allowed) ||
            !allowed.Contains(request.status))
        {
            throw new UnprocessableEntityException(
                $"Change status from '{order.Status}' to '{request.status}' not allowed.");
        }

        var previousStatus = order.Status;
        order.Status = request.status;

        if (request.status == OrderStatusEnum.Cancelled)
        {
            foreach (var item in order.OrderItems)
            {
                await productRepository.AddStockAsync(item.ProductId, item.Quantity, cancellationToken);
            }
        }

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("Order already changes, please try again");
        }

        logger.LogInformation("Order {OrderId} status change from {From} to {To}",
            order.Id, previousStatus, request.status);
    }
}
