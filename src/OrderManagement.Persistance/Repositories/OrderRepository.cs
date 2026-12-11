using Microsoft.EntityFrameworkCore;
using OrderManagement.Application;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using OrderManagement.Infrastructure.Exceptions;
using OrderManagement.Shared.Models.Orders;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Persistance.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly IApplicationDbContext _dbContext;

        public OrderRepository(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OrderViewModel> GetOrderByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var product = await _dbContext.Entity<Order>()
                .Include(x => x.OrderItems.Where(i => !i.IsDeleted))
                    .ThenInclude(x => x.Product)
                .Where(x => x.Id == id && !x.IsDeleted)
                .Select(x => new OrderViewModel
                {
                    Id = x.Id,
                    CustomerId = x.CustomerId,
                    ShippingAddress = x.ShippingAddress,
                    TotalAmount = x.TotalAmount,
                    Status = x.Status,
                    OrderItems = x.OrderItems.Select(item => new OrderItemsViewModel
                    {
                        Id = item.Id,
                        ProductId = item.ProductId,
                        ProductName = item.Product.Name,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice
                    }).ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (product is null)
                throw new NotFoundException();

            return product;
        }
    }
}
