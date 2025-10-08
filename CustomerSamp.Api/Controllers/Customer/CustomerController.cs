using CustomerSamp.Application.Customer.Commands;
using CustomerSamp.Application.Customer.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerSamp.Api.Controllers.Customer
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CustomerController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCustomerCommand command, CancellationToken ct)
        {
            var id = await _mediator.Send(command, ct);
            return NoContent();
        }

        [HttpGet("{id:guid}/orders")]
        public async Task<IActionResult> GetOrders(Guid id, CancellationToken ct)
        {
            var result = await _mediator.Send(new GetCustomerOrdersQuery(id), ct);
            return Ok(result);
        }
    }
}
