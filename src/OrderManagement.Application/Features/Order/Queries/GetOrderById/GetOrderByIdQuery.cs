using MediatR;
using OrderManagement.Shared.Models.Orders;

namespace OrderManagement.Application.Features.Order.Queries.GetOrderById;

public sealed record GetOrderByIdQuery(Guid id) : IRequest<OrderViewModel>;
