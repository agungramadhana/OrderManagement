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
    IApplicationDbContext dbContext,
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

                logger.LogWarning($"Idempotent replay: key={request.key} endpoint={request.endpoint} orderId={existing.OrderId}");
                return existing.OrderId!.Value;
            }

            throw new ConflictException("Request sedang diproses. Coba lagi beberapa saat.");
        }

        await dbContext.BeginTransactionAsync(cancellationToken);
        try
        {
            await InsertIdempotencyAsync(request, requestHash, cancellationToken);

            var order = await CreateOrderCoreAsync(request, cancellationToken);

            await orderRepository.CompleteIdempotencyAsync(
                request.endpoint, request.key,
                statusCode: 201,
                responseBody: order.Id.ToString(),
                orderId: order.Id,
                cancellationToken);

            await dbContext.CommitTransactionAsync(cancellationToken);

            logger.LogInformation("Order {OrderId} created by customer {CustomerId} total {Total}",
                order.Id, request.customerId, order.TotalAmount);

            return order.Id;
        }
        catch (DbUpdateException)
        {
            await dbContext.RollbackTransactionAsync(cancellationToken);
            throw new ConflictException("Request on process. please try again.");
        }
        catch
        {
            await dbContext.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    private async Task InsertIdempotencyAsync(CreateOrderCommand request, string requestHash, CancellationToken cancellationToken)
    {
        await orderRepository.InsertIdempotencyAsync(new IdempotencyRecords
        {
            Id = Guid.NewGuid(),
            Key = request.key,
            Endpoint = request.endpoint,
            RequestHash = requestHash,
            Status = StatusEnum.InProgress,
            ExpiresAt = DateTime.UtcNow.AddHours(24)
        }, cancellationToken);
    }

    private async Task<DomainOrder> CreateOrderCoreAsync(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var sortedItems = request.orderItems.OrderBy(x => x.productId).ToList();

        var products = await productRepository.GetProductsByIdsAsync(
            sortedItems.Select(x => x.productId).ToList(), cancellationToken);

        var productMap = products.ToDictionary(x => x.Id);

        var orderItems = new List<OrderItems>();
        decimal totalAmount = 0;

        foreach (var item in sortedItems)
        {
            if (!productMap.TryGetValue(item.productId, out var product))
                throw new NotFoundException($"Product with Id '{item.productId}' not found.");

            var affected = await productRepository.DeductProductStockAsync(item.productId, item.quantity, cancellationToken);

            if (affected == 0)
                throw new InsufficientStockException(product.Id, product.Name, product.StockQuantity, item.quantity);

            totalAmount += product.Price * item.quantity;

            orderItems.Add(new OrderItems
            {
                Id = Guid.NewGuid(),
                ProductId = item.productId,
                Quantity = item.quantity,
                UnitPrice = product.Price
            });
        }

        var order = new DomainOrder
        {
            Id = Guid.NewGuid(),
            CustomerId = request.customerId,
            ShippingAddress = request.shippingAddress,
            TotalAmount = totalAmount,
            Status = OrderStatusEnum.Pending,
            OrderItems = orderItems
        };

        await orderRepository.CreateOrderAsync(order, cancellationToken);
        return order;
    }

    private static string ComputeHash(CreateOrderCommand request)
    {
        var normalized = JsonSerializer.Serialize(new
        {
            request.customerId,
            request.shippingAddress,
            items = request.orderItems
                .OrderBy(x => x.productId)
                .Select(x => new { x.productId, x.quantity })
        });

        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
