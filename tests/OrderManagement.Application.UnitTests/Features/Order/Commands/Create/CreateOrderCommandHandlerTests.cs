using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using OrderManagement.Application.Exceptions;
using OrderManagement.Application.Features.Order.Commands.Create;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using OrderManagement.Shared.Enums;
using DomainOrder = OrderManagement.Domain.Entities.Order;

namespace OrderManagement.Application.UnitTests.Features.Order.Commands.Create;

public class CreateOrderCommandHandlerTests
{
    private static readonly Guid _productId = Guid.NewGuid();
    private static readonly Guid _orderId   = Guid.NewGuid();

    private static (IApplicationDbContext dbContext, IOrderRepository orderRepo, IProductRepository productRepo) BuildSharedMocks()
    {
        var dbContext = Substitute.For<IApplicationDbContext>();
        var orderRepo   = Substitute.For<IOrderRepository>();
        var productRepo = Substitute.For<IProductRepository>();

        orderRepo.GetIdempotencyAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
                 .Returns((IdempotencyRecords?)null);

        orderRepo.InsertIdempotencyAsync(Arg.Any<IdempotencyRecords>(), Arg.Any<CancellationToken>())
                 .Returns(
                     Task.CompletedTask,
                     Task.FromException(new DbUpdateException(
                         "Violation of UNIQUE KEY constraint 'UQ_H_IdempotencyRecords'",
                         new Exception()))
                 );

        productRepo.GetProductsByIdsAsync(Arg.Any<List<Guid>>(), Arg.Any<CancellationToken>())
                   .Returns(new List<Product>
                   {
                       new Product
                       {
                           Id            = _productId,
                           Name          = "Produk Test",
                           StockQuantity = 100,
                           Price         = 50_000m
                       }
                   });

        productRepo.DeductProductStockAsync(_productId, 5, Arg.Any<CancellationToken>())
                   .Returns(1);

        orderRepo.CreateOrderAsync(Arg.Any<DomainOrder>(), Arg.Any<CancellationToken>())
                 .Returns(ci => { var o = ci.Arg<DomainOrder>(); o.Id = _orderId; return _orderId; });

        orderRepo.CompleteIdempotencyAsync(
                     Arg.Any<string>(), Arg.Any<string>(),
                     Arg.Any<int>(), Arg.Any<string>(),
                     Arg.Any<Guid>(), Arg.Any<CancellationToken>())
                 .Returns(Task.CompletedTask);

        return (dbContext, orderRepo, productRepo);
    }

    private static CreateOrderCommandHandler BuildHandler(
        IApplicationDbContext dbContext, IOrderRepository orderRepo, IProductRepository productRepo) =>
        new(dbContext, orderRepo, productRepo, NullLogger<CreateOrderCommandHandler>.Instance);

    [Fact]
    public async Task SameKey_TwoRequestsConcurrent_OneSucceeds_OneGets409_OneOrderCreated()
    {
        var cmd = new CreateOrderCommand(
            key:             "race-key-1",
            endpoint:        "/api/v1/order",
            customerId:      Guid.NewGuid(),
            orderItems:      [new CreateOrderItemsCommand(_productId, 5)],
            shippingAddress: "Jl. Test No. 1"
        );

        var (dbContext, orderRepo, productRepo) = BuildSharedMocks();
        var handler = BuildHandler(dbContext, orderRepo, productRepo);

        var barrier = new Barrier(participantCount: 2);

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

        var exceptions = results.Where(x => x is not null).ToList();
        var successes  = results.Where(x => x is null).ToList();

        Assert.Single(successes);

        Assert.Single(exceptions);
        var conflict = Assert.IsType<ConflictException>(exceptions[0]);
        Assert.Equal(409, conflict.StatusCode);

        await orderRepo.Received(1)
              .CreateOrderAsync(Arg.Any<DomainOrder>(), Arg.Any<CancellationToken>());

        await orderRepo.Received(1)
              .CompleteIdempotencyAsync(
                  cmd.endpoint, cmd.key, 201,
                  Arg.Any<string>(), _orderId, Arg.Any<CancellationToken>());

        await productRepo.Received(1)
              .GetProductsByIdsAsync(Arg.Any<List<Guid>>(), Arg.Any<CancellationToken>());

        await productRepo.Received(1)
              .DeductProductStockAsync(_productId, 5, Arg.Any<CancellationToken>());

        await dbContext.Received(2)
              .BeginTransactionAsync(Arg.Any<CancellationToken>());

        await dbContext.Received(1)
              .CommitTransactionAsync(Arg.Any<CancellationToken>());

        await dbContext.Received(1)
              .RollbackTransactionAsync(Arg.Any<CancellationToken>());
    }
}
