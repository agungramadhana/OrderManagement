using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using OrderManagement.Application.Exceptions;
using OrderManagement.Application.Features.Order.Commands.UpdateStatus;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using OrderManagement.Shared.Enums;
using DomainOrder = OrderManagement.Domain.Entities.Order;

namespace OrderManagement.Application.UnitTests.Features.Order.Commands.UpdateStatus;

public class UpdateOrderStatusCommandHandlerTests
{
    private static readonly Guid _orderId = Guid.NewGuid();
    private static readonly Guid _productA = Guid.NewGuid();
    private static readonly Guid _productB = Guid.NewGuid();

    private static DomainOrder BuildOrder(OrderStatusEnum status) => new()
    {
        Id = _orderId,
        CustomerId = Guid.NewGuid(),
        Status = status,
        OrderItems =
        [
            new OrderItems { Id = Guid.NewGuid(), ProductId = _productA, Quantity = 2 },
            new OrderItems { Id = Guid.NewGuid(), ProductId = _productB, Quantity = 3 }
        ]
    };

    private static UpdateOrderStatusCommandHandler BuildHandler(
        IOrderRepository orderRepo, IProductRepository productRepo) =>
        new(orderRepo, productRepo, NullLogger<UpdateOrderStatusCommandHandler>.Instance);

    [Fact]
    public async Task ConcurrentDoubleCancel_OnlyOneWins_StockRestoredExactlyOnce()
    {
        var orderRepo = Substitute.For<IOrderRepository>();
        var productRepo = Substitute.For<IProductRepository>();

        orderRepo.GetOrderWithItemsAsync(_orderId, Arg.Any<CancellationToken>())
                 .Returns(BuildOrder(OrderStatusEnum.Pending));

        orderRepo.TransitionStatusAsync(_orderId, OrderStatusEnum.Pending, OrderStatusEnum.Cancelled, Arg.Any<CancellationToken>())
                 .Returns(1, 0);

        var handler = BuildHandler(orderRepo, productRepo);

        var barrier = new Barrier(participantCount: 2);
        var cmd = new UpdateOrderStatusCommand(orderId: _orderId, status: OrderStatusEnum.Cancelled);

        var task1 = Task.Run(async () =>
        {
            barrier.SignalAndWait();
            return await Record.ExceptionAsync(() => handler.Handle(cmd, CancellationToken.None));
        });

        var task2 = Task.Run(async () =>
        {
            barrier.SignalAndWait();
            return await Record.ExceptionAsync(() => handler.Handle(cmd, CancellationToken.None));
        });

        var results = await Task.WhenAll(task1, task2);

        Assert.Single(results, x => x is null);
        var conflict = Assert.IsType<ConflictException>(results.Single(x => x is not null));
        Assert.Equal(409, conflict.StatusCode);

        await productRepo.Received(1).AddStockAsync(_productA, 2, Arg.Any<CancellationToken>());
        await productRepo.Received(1).AddStockAsync(_productB, 3, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CancelOrder_RestoresStockForEveryItem()
    {
        var orderRepo = Substitute.For<IOrderRepository>();
        var productRepo = Substitute.For<IProductRepository>();

        orderRepo.GetOrderWithItemsAsync(_orderId, Arg.Any<CancellationToken>())
                 .Returns(BuildOrder(OrderStatusEnum.Confirmed));

        orderRepo.TransitionStatusAsync(_orderId, OrderStatusEnum.Confirmed, OrderStatusEnum.Cancelled, Arg.Any<CancellationToken>())
                 .Returns(1);

        var handler = BuildHandler(orderRepo, productRepo);
        var cmd = new UpdateOrderStatusCommand(orderId: _orderId, status: OrderStatusEnum.Cancelled);

        await handler.Handle(cmd, CancellationToken.None);

        await productRepo.Received(1).AddStockAsync(_productA, 2, Arg.Any<CancellationToken>());
        await productRepo.Received(1).AddStockAsync(_productB, 3, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task InvalidTransition_RejectedBeforeAnyWrite()
    {
        var orderRepo = Substitute.For<IOrderRepository>();
        var productRepo = Substitute.For<IProductRepository>();

        orderRepo.GetOrderWithItemsAsync(_orderId, Arg.Any<CancellationToken>())
                 .Returns(BuildOrder(OrderStatusEnum.Delivered));

        var handler = BuildHandler(orderRepo, productRepo);
        var cmd = new UpdateOrderStatusCommand(orderId: _orderId, status: OrderStatusEnum.Cancelled);

        await Assert.ThrowsAsync<UnprocessableEntityException>(
            () => handler.Handle(cmd, CancellationToken.None));

        await orderRepo.DidNotReceiveWithAnyArgs()
            .TransitionStatusAsync(default, default, default, default);
        await productRepo.DidNotReceiveWithAnyArgs()
            .AddStockAsync(default, default, default);
    }

    [Fact]
    public async Task CasMiss_ReturnsConflictWithoutTouchingStock()
    {
        var orderRepo = Substitute.For<IOrderRepository>();
        var productRepo = Substitute.For<IProductRepository>();

        orderRepo.GetOrderWithItemsAsync(_orderId, Arg.Any<CancellationToken>())
                 .Returns(BuildOrder(OrderStatusEnum.Pending));

        orderRepo.TransitionStatusAsync(_orderId, OrderStatusEnum.Pending, OrderStatusEnum.Confirmed, Arg.Any<CancellationToken>())
                 .Returns(0);

        var handler = BuildHandler(orderRepo, productRepo);
        var cmd = new UpdateOrderStatusCommand(orderId: _orderId, status: OrderStatusEnum.Confirmed);

        await Assert.ThrowsAsync<ConflictException>(
            () => handler.Handle(cmd, CancellationToken.None));

        await productRepo.DidNotReceiveWithAnyArgs()
            .AddStockAsync(default, default, default);
    }
}
