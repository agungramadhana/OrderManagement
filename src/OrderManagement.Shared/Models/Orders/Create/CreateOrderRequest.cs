using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Shared.Models.Orders.Create;

public sealed class CreateOrderRequest
{
    public Guid CustomerId { get; set; }
    public List<CreateOrderItemsRequest> OrderItems { get; set; } = new();
    public string ShippingAddress { get; set; } = string.Empty;
}

public sealed class CreateOrderItemsRequest
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}
