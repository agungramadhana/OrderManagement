using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Features.Order.Commands.Create;
using OrderManagement.Shared.Models.Orders.Create;
using OrderManagement.WebApi.Infrastructures.Filters;

namespace OrderManagement.WebApi.Controllers;

public class OrderController : BaseApiController
{
    [HttpGet]
    public IActionResult GetOrders()
    {
        return Ok();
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
