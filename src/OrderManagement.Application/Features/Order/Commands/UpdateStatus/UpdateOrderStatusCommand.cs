using MediatR;
using OrderManagement.Shared.Enums;

namespace OrderManagement.Application.Features.Order.Commands.UpdateStatus;

public sealed record UpdateOrderStatusCommand(
    Guid orderId,
    OrderStatusEnum status
) : IRequest;
