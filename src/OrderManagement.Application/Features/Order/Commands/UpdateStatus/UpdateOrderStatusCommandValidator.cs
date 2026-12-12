using FluentValidation;
using OrderManagement.Shared.Enums;

namespace OrderManagement.Application.Features.Order.Commands.UpdateStatus;

public sealed class UpdateOrderStatusCommandValidator : AbstractValidator<UpdateOrderStatusCommand>
{
    private static readonly OrderStatusEnum[] _validStatuses =
        Enum.GetValues<OrderStatusEnum>();

    public UpdateOrderStatusCommandValidator()
    {
        RuleFor(x => x.orderId)
            .NotEmpty()
            .WithMessage("OrderId is required.")
            .WithErrorCode("ORDER_ID_REQUIRED");

        RuleFor(x => x.status)
            .Must(s => _validStatuses.Contains(s))
            .WithMessage("Status is not recognized.")
            .WithErrorCode("INVALID_STATUS");
    }
}
