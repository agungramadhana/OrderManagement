using Microsoft.EntityFrameworkCore;
using OrderManagement.Application;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using OrderManagement.Infrastructure.Exceptions;
using OrderManagement.Shared.Models.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Persistance.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly IApplicationDbContext _dbContext;

        public ProductRepository(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> DeductProductStockAsync(Guid productId, int quantity, CancellationToken cancellationToken = default)
        {
            var affectedRows = await _dbContext.Entity<Product>()
                .Where(p =>
                    p.Id == productId &&
                    p.StockQuantity >= quantity)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(
                        p => p.StockQuantity,
                        p => p.StockQuantity - quantity),
                    cancellationToken);

            if (affectedRows == 0)
            {
                throw new InsufficientStockException();
            }

            return affectedRows;
        }

        public async Task<List<ProductViewModel>> GetAllProductAsync(CancellationToken cancellationToken = default)
        {
            var products = await _dbContext.Entity<Product>()
                .Where(x => !x.IsDeleted)
                .Select(X => new ProductViewModel
                {
                    Id = X.Id,
                    Name = X.Name,
                    Price = X.Price,
                    StockQuantity = X.StockQuantity
                })
                .ToListAsync(cancellationToken);


            return products;
        }
    }
}
