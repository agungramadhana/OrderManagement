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
    [Fact]
    public async Task SameKey_SecondRequestHitsUniqueConstraint_Throws409_NoOrderCreated()
    {
        var productId = Guid.NewGuid();
        var cmd = new CreateOrderCommand(
            key:             "race-key-1",
            endpoint:        "/api/v1/order",
            customerId:      Guid.NewGuid(),
            orderItems:      [new CreateOrderItemsCommand(productId, 5)],
            shippingAddress: "Jl. Test No. 1"
        );

        var orderRepo   = Substitute.For<IOrderRepository>();
        var productRepo = Substitute.For<IProductRepository>();

        orderRepo.GetIdempotencyAsync(cmd.endpoint, cmd.key, Arg.Any<CancellationToken>())
                 .Returns((IdempotencyRecords?)null);

        orderRepo.InsertIdempotencyAsync(Arg.Any<IdempotencyRecords>(), Arg.Any<CancellationToken>())
                 .ThrowsAsync(new DbUpdateException("Violation of UNIQUE KEY constraint", new Exception()));

        var handler = new CreateOrderCommandHandler(
            orderRepo, productRepo, NullLogger<CreateOrderCommandHandler>.Instance);

        var act = () => handler.Handle(cmd, CancellationToken.None);

        var ex = await Assert.ThrowsAsync<ConflictException>(act);
        Assert.Equal(409, ex.StatusCode);

        await orderRepo.DidNotReceive()
              .CreateOrderAsync(Arg.Any<DomainOrder>(), Arg.Any<CancellationToken>());

        await productRepo.DidNotReceive()
              .DeductProductStockAsync(Arg.Any<Guid>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
    }
}
