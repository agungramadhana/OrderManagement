using MediatR;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Windows.Input;

namespace OrderManagement.Application.Features.Order.Commands.Create;

public sealed record CreateOrderCommand(
    string key, 
    string endpoint, 
    Guid customerId, 
    IReadOnlyList<CreateOrderItemsCommand> orderItems,
    string shippingAddress
    ) : IRequest<Unit>;

public sealed record CreateOrderItemsCommand(Guid productId, int quantity);