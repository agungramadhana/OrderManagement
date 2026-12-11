using OrderManagement.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Shared.Models.Orders
{
    public class OrderViewModel
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string ShippingAddress { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; } = decimal.Zero;
        public OrderStatusEnum Status { get; set; }
        public DateTime CreatedDate { get; set; }

        public List<OrderItemsViewModel> OrderItems = new();
    }

    public class OrderItemsViewModel
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
