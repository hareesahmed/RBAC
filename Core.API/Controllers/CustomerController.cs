using Core.Application.Customer.Commands;
using Core.Application.Customer.Queries;
using Core.Domain.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Core.API.Controllers
{
    [ApiController]
    [Route("api/v1/customer")]
    [Tags("Customer")]
    public class CustomerController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CustomerController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAllCustomer")]
        public async Task<IActionResult> GetAllCustomer()
        {
            var result = await _mediator.Send(new GetAllCustomersQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetCustomerByExtId")]
        public async Task<IActionResult> GetCustomerByExtId(Guid extId)
        {
            var result = await _mediator.Send(new GetCustomerByExtIdQuery(extId));
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreateCustomer")]
        public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerCommand command)
        {
            var response = await _mediator.Send(command);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("UpdateCustomerByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateCustomerByExtId([FromBody] UpdateCustomerCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteCustomerByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteCustomerByExtId(Guid extId)
        {
            var result = await _mediator.Send(new DeleteCustomerCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
