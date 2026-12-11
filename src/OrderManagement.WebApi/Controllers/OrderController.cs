using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Features.Order.Commands.Create;
using OrderManagement.Application.Features.Order.Queries.GetOrderById;
using OrderManagement.Application.Features.Order.Queries.GetPaginatedOrder;
using OrderManagement.Shared.Models.Orders;
using OrderManagement.WebApi.Infrastructures.Filters;
using System.Threading.Tasks;

namespace OrderManagement.WebApi.Controllers;

public class OrderController : BaseApiController
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOrderById(Guid id, CancellationToken ct)
    {
        var query = new GetOrderByIdQuery(id: id);

        var result = await Mediator.Send(query, ct);

        return StatusCode(StatusCodes.Status200OK, result);
    }

    [HttpGet]
    public async Task<IActionResult> GetOrderPaginated([FromQuery]PagedOrderRequest request, CancellationToken ct)
    {
        var query = new GetPaginatedOrderQuery(request);

        var result = await Mediator.Send(query, ct);

        return StatusCode(StatusCodes.Status200OK, result);
    }

    [HttpPost]
    [ServiceFilter(typeof(IdempotencyKeyFilter))]
    public async Task<IActionResult> CreateOrder(
        [FromBody] CreateOrderRequest request,
        CancellationToken ct)
    {
        var key      = (string)HttpContext.Items["IdempotencyKey"]!;
        var endpoint = (string)HttpContext.Items["EndpointTemplate"]!;

        var cmd = new CreateOrderCommand(
            key:             key,
            endpoint:        endpoint,
            customerId:      request.CustomerId,
            orderItems:      request.OrderItems
                                 .Select(i => new CreateOrderItemsCommand(i.ProductId, i.Quantity))
                                 .ToList(),
            shippingAddress: request.ShippingAddress);

        var result = await Mediator.Send(cmd, ct);

        return StatusCode(StatusCodes.Status201Created, result);
    }
}
