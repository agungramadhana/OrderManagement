using FluentValidation;

namespace OrderManagement.Application.Features.Order.Commands.Create;

public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.customerId)
            .NotEmpty()
            .WithMessage("CustomerId is required.")
            .WithErrorCode("CUSTOMER_ID_REQUIRED");

        RuleFor(x => x.shippingAddress)
            .NotEmpty()
            .WithMessage("ShippingAddress is required.")
            .WithErrorCode("SHIPPING_ADDRESS_REQUIRED")
            .MaximumLength(500)
            .WithMessage("ShippingAddress is too long.")
            .WithErrorCode("SHIPPING_ADDRESS_TOO_LONG");

        RuleFor(x => x.orderItems)
            .NotEmpty()
            .WithMessage("Order must have at least one item.")
            .WithErrorCode("ORDER_ITEMS_REQUIRED");

        RuleForEach(x => x.orderItems)
            .ChildRules(item =>
            {
                item.RuleFor(i => i.productId)
                    .NotEmpty()
                    .WithMessage("ProductId is required.")
                    .WithErrorCode("PRODUCT_ID_REQUIRED");

                item.RuleFor(i => i.quantity)
                    .GreaterThan(0)
                    .WithMessage("Quantity must be a positive number.")
                    .WithErrorCode("QUANTITY_MUST_BE_POSITIVE");
            });

        RuleFor(x => x.orderItems)
            .Must(items =>
            {
                if (items is null || items.Count == 0) return true;
                var ids = items.Select(i => i.productId).ToList();
                return ids.Count == ids.Distinct().Count();
            })
            .WithMessage("Order must not contain duplicate ProductIds.")
            .WithErrorCode("DUPLICATE_PRODUCT_ID");
    }
}
