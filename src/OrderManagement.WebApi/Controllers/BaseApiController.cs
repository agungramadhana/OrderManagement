using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace OrderManagement.WebApi.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class BaseApiController : ControllerBase
    {
        private IMediator? _mediator;
        protected IMediator Mediator => _mediator ??= HttpContext.RequestServices.GetService<IMediator>() ?? throw new Exception("Mediator is required");
    }
}
