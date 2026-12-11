using FluentValidation;

namespace OrderManagement.Application.Features.Order.Commands.Create;

public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.customerId)
            .NotEmpty()
            .WithMessage("CustomerId wajib diisi.")
            .WithErrorCode("CUSTOMER_ID_REQUIRED");

        RuleFor(x => x.shippingAddress)
            .NotEmpty()
            .WithMessage("ShippingAddress wajib diisi.")
            .WithErrorCode("SHIPPING_ADDRESS_REQUIRED")
            .MaximumLength(500)
            .WithMessage("ShippingAddress tidak boleh melebihi 500 karakter.")
            .WithErrorCode("SHIPPING_ADDRESS_TOO_LONG");

        RuleFor(x => x.orderItems)
            .NotEmpty()
            .WithMessage("Order harus memiliki setidaknya satu item.")
            .WithErrorCode("ORDER_ITEMS_REQUIRED");

        RuleForEach(x => x.orderItems)
            .ChildRules(item =>
            {
                item.RuleFor(i => i.productId)
                    .NotEmpty()
                    .WithMessage("ProductId wajib diisi.")
                    .WithErrorCode("PRODUCT_ID_REQUIRED");

                item.RuleFor(i => i.quantity)
                    .GreaterThan(0)
                    .WithMessage("Quantity harus lebih dari 0.")
                    .WithErrorCode("QUANTITY_MUST_BE_POSITIVE");
            });

        RuleFor(x => x.orderItems)
            .Must(items =>
            {
                if (items is null || items.Count == 0) return true;
                var ids = items.Select(i => i.productId).ToList();
                return ids.Count == ids.Distinct().Count();
            })
            .WithMessage("Order tidak boleh mengandung ProductId yang sama lebih dari satu kali.")
            .WithErrorCode("DUPLICATE_PRODUCT_ID");
    }
}
