using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Features.Product.Queries.GetAll;

namespace OrderManagement.WebApi.Controllers
{
    public class ProductController : BaseApiController
    {
        [HttpGet]
        public async Task<IActionResult> GetAllProducts(CancellationToken cancellationToken)
        {
            var products = await Mediator.Send(new GetAllProductQuery(), cancellationToken);

            return Ok(products);
        }
    }
}
