using MediatR;
using OrderManagement.Shared.Models.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Application.Features.Product.Queries.GetAll;

public sealed record GetAllProductQuery : IRequest<List<ProductViewModel>>;
