using OrderManagement.Shared.Enums;

namespace OrderManagement.Shared.Models.Orders;

public sealed class UpdateOrderStatusRequest
{
    public OrderStatusEnum Status { get; set; }
}
