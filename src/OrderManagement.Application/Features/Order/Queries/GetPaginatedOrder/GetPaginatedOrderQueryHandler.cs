using MediatR;
using OrderManagement.Application.Interfaces;
using OrderManagement.Shared.Models.Orders;
using OrderManagement.Shared.Models.Paginated;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Application.Features.Order.Queries.GetPaginatedOrder
{
    public class GetPaginatedOrderQueryHandler(IOrderRepository repository) : IRequestHandler<GetPaginatedOrderQuery, PagedResult<OrderViewModel>>
    {
        public async Task<PagedResult<OrderViewModel>> Handle(GetPaginatedOrderQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetOrdersAsync(request.request, cancellationToken);
        }
    }
}
