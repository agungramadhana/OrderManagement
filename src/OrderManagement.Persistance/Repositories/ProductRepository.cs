using Microsoft.EntityFrameworkCore;
using OrderManagement.Application;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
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
