using OrderManagement.Shared.Enums;
using OrderManagement.Shared.Models.Paginated;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Shared.Models.Orders
{
    public class PagedOrderRequest : PaginatedViemModel
    {
        public OrderStatusEnum? Status { get; set; }
        public Guid? customerId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
