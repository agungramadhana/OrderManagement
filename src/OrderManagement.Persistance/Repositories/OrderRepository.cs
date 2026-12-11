using Microsoft.EntityFrameworkCore;
using OrderManagement.Application;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using OrderManagement.Infrastructure.Exceptions;
using OrderManagement.Persistance.Extensions;
using OrderManagement.Shared.Models.Orders;
using OrderManagement.Shared.Models.Paginated;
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
                    CreatedDate = x.CreatedAt,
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

        public async Task<PagedResult<OrderViewModel>> GetOrdersAsync(PagedOrderRequest request, CancellationToken cancellationToken = default)
        {
            var query = _dbContext.Entity<Order>()
                .AsNoTracking()
                .Where(x => !x.IsDeleted)
                .AsQueryable();

            if (request.Status is not null)
                query = query.Where(x => x.Status == request.Status);

            if (request.customerId is not null)
                query = query.Where(x => x.CustomerId == request.customerId);

            if (request.StartDate is not null && request.EndDate is not null)
                query = query.Where(x => x.CreatedAt >= request.StartDate && x.CreatedAt <= request.EndDate);

            var result = await query.Where(x => !x.IsDeleted)
                .Select(x => new OrderViewModel
                {
                    Id = x.Id,
                    CustomerId = x.CustomerId,
                    ShippingAddress = x.ShippingAddress,
                    TotalAmount = x.TotalAmount,
                    Status = x.Status,
                    CreatedDate = x.CreatedAt
                })
                .OrderByDescending(x => x.CreatedDate)
                .ToPagedResultAsync(request.Page, request.Size, cancellationToken);

            return result;
        }
    }
}
