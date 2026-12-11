using MediatR;
using OrderManagement.Application.Interfaces;
using OrderManagement.Shared.Models.Orders;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Application.Features.Order.Queries.GetOrderById
{
    public class GetOrderByIdQueryHandler(IOrderRepository repository) : IRequestHandler<GetOrderByIdQuery, OrderViewModel>
    {
        public async Task<OrderViewModel> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetOrderByIdAsync(request.id, cancellationToken);
        }
    }
}
