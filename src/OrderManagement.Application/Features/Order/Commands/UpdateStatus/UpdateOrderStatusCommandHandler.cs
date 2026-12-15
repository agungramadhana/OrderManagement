using MediatR;
using Microsoft.Extensions.Logging;
using OrderManagement.Application.Exceptions;
using OrderManagement.Application.Interfaces;
using OrderManagement.Shared.Enums;
using DomainOrder = OrderManagement.Domain.Entities.Order;

namespace OrderManagement.Application.Features.Order.Commands.UpdateStatus;

public class UpdateOrderStatusCommandHandler(
    IOrderRepository orderRepository,
    IProductRepository productRepository,
    ILogger<UpdateOrderStatusCommandHandler> logger
) : IRequestHandler<UpdateOrderStatusCommand>
{
    private static readonly Dictionary<OrderStatusEnum, OrderStatusEnum[]> _allowedTransitions = new()
    {
        [OrderStatusEnum.Pending] = [OrderStatusEnum.Confirmed, OrderStatusEnum.Cancelled],
        [OrderStatusEnum.Confirmed] = [OrderStatusEnum.Shipped, OrderStatusEnum.Cancelled],
        [OrderStatusEnum.Shipped] = [OrderStatusEnum.Delivered],
        [OrderStatusEnum.Delivered] = [],
        [OrderStatusEnum.Cancelled] = []
    };

    public async Task Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetOrderWithItemsAsync(request.orderId, cancellationToken);

        if (order is null)
            throw new NotFoundException("Order not found.");

        if (!_allowedTransitions.TryGetValue(order.Status, out var allowed) ||
            !allowed.Contains(request.status))
        {
            throw new UnprocessableEntityException(
                $"Change status from '{order.Status}' to '{request.status}' not allowed.");
        }

        var affected = await orderRepository.TransitionStatusAsync(
            request.orderId, order.Status, request.status, cancellationToken);

        if (affected == 0)
            throw new ConflictException("Order already changes, please try again");

        var previousStatus = order.Status;

        if (request.status == OrderStatusEnum.Cancelled)
        {
            foreach (var item in order.OrderItems.OrderBy(x => x.ProductId))
            {
                await productRepository.AddStockAsync(item.ProductId, item.Quantity, cancellationToken);
            }
        }

        logger.LogInformation("Order {OrderId} status change from {From} to {To}",
            order.Id, previousStatus, request.status);
    }
}
