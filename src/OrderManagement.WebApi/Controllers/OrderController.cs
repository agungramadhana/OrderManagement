using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Features.Order.Commands.Create;
using OrderManagement.Application.Features.Order.Commands.UpdateStatus;
using OrderManagement.Application.Features.Order.Queries.GetOrderById;
using OrderManagement.Application.Features.Order.Queries.GetPaginatedOrder;
using OrderManagement.Shared.Enums;
using OrderManagement.Shared.Models.Orders;
using OrderManagement.WebApi.Infrastructures.Filters;

namespace OrderManagement.WebApi.Controllers;

public class OrderController : BaseApiController
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOrderById(Guid id, CancellationToken ct)
    {
        var result = await Mediator.Send(new GetOrderByIdQuery(id: id), ct);
        return StatusCode(StatusCodes.Status200OK, result);
    }

    [HttpGet]
    public async Task<IActionResult> GetOrderPaginated(
        [FromQuery] PagedOrderRequest request,
        CancellationToken ct)
    {
        var result = await Mediator.Send(new GetPaginatedOrderQuery(request), ct);
        return StatusCode(StatusCodes.Status200OK, result);
    }

    [HttpPost]
    [ServiceFilter(typeof(IdempotencyKeyFilter))]
    public async Task<IActionResult> CreateOrder(
        [FromBody] CreateOrderRequest request,
        CancellationToken ct)
    {
        var key = (string)HttpContext.Items["IdempotencyKey"]!;
        var endpoint = (string)HttpContext.Items["Endpoint"]!;

        var cmd = new CreateOrderCommand(
            key: key,
            endpoint: endpoint,
            customerId: request.CustomerId,
            orderItems: request.OrderItems
                                 .Select(i => new CreateOrderItemsCommand(i.ProductId, i.Quantity))
                                 .ToList(),
            shippingAddress: request.ShippingAddress);

        var orderId = await Mediator.Send(cmd, ct);
        return StatusCode(StatusCodes.Status201Created, orderId);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateOrderStatus(
        Guid id,
        [FromBody] UpdateOrderStatusRequest request,
        CancellationToken ct)
    {
        var cmd = new UpdateOrderStatusCommand(
            orderId: id,
            status: request.Status);

        await Mediator.Send(cmd, ct);
        return StatusCode(StatusCodes.Status200OK);
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> CancelOrder(Guid id, CancellationToken ct)
    {
        var cmd = new UpdateOrderStatusCommand(
            orderId: id,
            status: OrderStatusEnum.Cancelled);

        await Mediator.Send(cmd, ct);
        return StatusCode(StatusCodes.Status200OK);
    }
}
