using MediatR;

namespace OrderManagement.Application.Features.Order.Commands.Create;

public sealed record CreateOrderCommand(
    string key,
    string endpoint,
    Guid customerId,
    IReadOnlyList<CreateOrderItemsCommand> orderItems,
    string shippingAddress
) : IRequest<Guid>;

public sealed record CreateOrderItemsCommand(Guid productId, int quantity);
