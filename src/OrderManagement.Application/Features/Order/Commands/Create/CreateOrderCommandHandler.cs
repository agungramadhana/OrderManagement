using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OrderManagement.Application.Exceptions;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using OrderManagement.Shared.Enums;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DomainOrder = OrderManagement.Domain.Entities.Order;

namespace OrderManagement.Application.Features.Order.Commands.Create;

public class CreateOrderCommandHandler(
    IOrderRepository orderRepository,
    IProductRepository productRepository,
    ILogger<CreateOrderCommandHandler> logger
) : IRequestHandler<CreateOrderCommand, Guid>
{
    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var requestHash = ComputeHash(request);

        var existing = await orderRepository.GetIdempotencyAsync(request.endpoint, request.key, cancellationToken);

        if (existing is not null)
        {
            if (existing.Status == StatusEnum.Completed)
            {
                if (existing.RequestHash != requestHash)
                    throw new UnprocessableEntityException("Idempotency-Key sudah dipakai dengan payload berbeda.");

                logger.LogWarning("Idempotent replay: key={Key} endpoint={Endpoint} orderId={OrderId}",
                    request.key, request.endpoint, existing.OrderId);
                return existing.OrderId!.Value;
            }

            throw new ConflictException("Request sedang diproses. Coba lagi beberapa saat.");
        }

        var idempotencyRecord = new IdempotencyRecords
        {
            Id          = Guid.NewGuid(),
            Key         = request.key,
            Endpoint    = request.endpoint,
            RequestHash = requestHash,
            Status      = StatusEnum.InProgress,
            ExpiresAt   = DateTime.UtcNow.AddHours(24)
        };

        try
        {
            await orderRepository.InsertIdempotencyAsync(idempotencyRecord, cancellationToken);
        }
        catch (DbUpdateException)
        {
            throw new ConflictException("Request on process. please try again.");
        }

        var sortedItems = request.orderItems.OrderBy(i => i.productId).ToList();

        var orderItems = new List<OrderItems>();
        decimal totalAmount = 0;

        foreach (var item in sortedItems)
        {
            var product = await productRepository.GetProductByIdAsync(item.productId, cancellationToken);

            if (product is null)
                throw new NotFoundException($"Product with Id '{item.productId}' not found.");

            var affected = await productRepository.DeductProductStockAsync(item.productId, item.quantity, cancellationToken);

            if (affected == 0)
                throw new InsufficientStockException(product.Id, product.Name, product.StockQuantity, item.quantity);

            var unitPrice = product.Price;
            totalAmount += unitPrice * item.quantity;

            orderItems.Add(new OrderItems
            {
                Id        = Guid.NewGuid(),
                ProductId = item.productId,
                Quantity  = item.quantity,
                UnitPrice = unitPrice
            });
        }

        var order = new DomainOrder
        {
            Id              = Guid.NewGuid(),
            CustomerId      = request.customerId,
            ShippingAddress = request.shippingAddress,
            TotalAmount     = totalAmount,
            Status          = OrderStatusEnum.Pending,
            OrderItems      = orderItems
        };

        await orderRepository.CreateOrderAsync(order, cancellationToken);

        await orderRepository.CompleteIdempotencyAsync(
            request.endpoint, request.key,
            statusCode:   201,
            responseBody: order.Id.ToString(),
            orderId:      order.Id,
            cancellationToken);

        logger.LogInformation("Order {OrderId} created by customer {CustomerId} total {Total}",
            order.Id, order.CustomerId, order.TotalAmount);

        return order.Id;
    }

    private static string ComputeHash(CreateOrderCommand request)
    {
        var normalized = JsonSerializer.Serialize(new
        {
            request.customerId,
            request.shippingAddress,
            items = request.orderItems
                .OrderBy(i => i.productId)
                .Select(i => new { i.productId, i.quantity })
        });

        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
