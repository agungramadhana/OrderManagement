using MediatR;
using OrderManagement.Shared.Models.Orders;
using OrderManagement.Shared.Models.Paginated;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Application.Features.Order.Queries.GetPaginatedOrder;

public sealed record GetPaginatedOrderQuery(PagedOrderRequest request) : IRequest<PagedResult<OrderViewModel>>;
