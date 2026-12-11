using MediatR;
using OrderManagement.Application.Interfaces;
using OrderManagement.Shared.Models.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Application.Features.Product.Queries.GetAll
{
    public class GetAllProductQueryHandler : IRequestHandler<GetAllProductQuery, List<ProductViewModel>>
    {
        private readonly IProductRepository _repository;

        public GetAllProductQueryHandler(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ProductViewModel>> Handle(GetAllProductQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetAllProductAsync(cancellationToken);
        }
    }
}
