using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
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

    private static (IOrderRepository orderRepo, IProductRepository productRepo) BuildSharedMocks()
    {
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

        productRepo.GetProductByIdAsync(_productId, Arg.Any<CancellationToken>())
                   .Returns(new Product
                   {
                       Id            = _productId,
                       Name          = "Produk Test",
                       StockQuantity = 100,
                       Price         = 50_000m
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

        return (orderRepo, productRepo);
    }

    private static CreateOrderCommandHandler BuildHandler(
        IOrderRepository orderRepo, IProductRepository productRepo) =>
        new(orderRepo, productRepo, NullLogger<CreateOrderCommandHandler>.Instance);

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

        var (orderRepo, productRepo) = BuildSharedMocks();
        var handler = BuildHandler(orderRepo, productRepo);

        // Barrier memastikan kedua Task.Run mulai pada saat yang sama
        var barrier = new Barrier(participantCount: 2);

        //execute 2 task secara bersamaan, task 2 akan gagal karena constraint unik (endpoint, key) di DB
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

        var exceptions = results.Where(r => r is not null).ToList();
        var successes  = results.Where(r => r is null).ToList();

        // Tepat satu berhasil (null = tidak ada exception)
        Assert.Single(successes);

        // request ke dua gagal dengan 409
        Assert.Single(exceptions);
        var conflict = Assert.IsType<ConflictException>(exceptions[0]);
        Assert.Equal(409, conflict.StatusCode);

        // Order hanya dibuat satu kali
        await orderRepo.Received(1)
              .CreateOrderAsync(Arg.Any<DomainOrder>(), Arg.Any<CancellationToken>());

        // Idempotency di-complete satu kali 
        await orderRepo.Received(1)
              .CompleteIdempotencyAsync(
                  cmd.endpoint, cmd.key, 201,
                  Arg.Any<string>(), _orderId, Arg.Any<CancellationToken>());

        // Stok hanya dikurangin satu kali
        await productRepo.Received(1)
              .DeductProductStockAsync(_productId, 5, Arg.Any<CancellationToken>());
    }
}
