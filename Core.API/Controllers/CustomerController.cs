using Core.Application.Customer.Commands;
using Core.Application.Customer.Queries;
using Core.Domain.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Core.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CustomerController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet("{extId}")]
        public async Task<IActionResult> GetCustomerById(Guid extId)
        {
            var result = await _mediator.Send(new GetCustomerByIdQuery(extId));
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCustomers()
        {
            var result = await _mediator.Send(new GetAllCustomersQuery());
            return StatusCode(result.StatusCode, result);
        }
        [HttpPost]
        public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerCommand command)
        {
            var response = await _mediator.Send(command);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateCustomer([FromBody] UpdateCustomerCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{extId}")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteCustomer(Guid extId)
        {
            var result = await _mediator.Send(new DeleteCustomerCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
