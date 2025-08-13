using Core.Application.Discount.Commands;
using Core.Application.Discount.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Core.API.Controllers
{
 
    [Route("api/v1/discount")]
    [ApiController]
    [Tags("Discount")]
    public class DiscountController : ControllerBase
    {
        private readonly IMediator _mediator;
        public DiscountController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAllDiscount")]
        public async Task<IActionResult> GetAllDiscount()
        {
            var result = await _mediator.Send(new GetAllDiscountsQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetDiscountByExtId")]
        public async Task<IActionResult> GetDiscountByExtId(Guid extId)
        {
            var result = await _mediator.Send(new GetDiscountByExtIdQuery { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
        [HttpPost("CreateDiscount")]
        public async Task<IActionResult> CreateDiscount([FromBody] CreateDiscountCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }
        [HttpPut("UpdateDiscountByExtId")]
        public async Task<IActionResult> UpdateDiscountByExtId([FromBody] UpdateDiscountCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }
        [HttpDelete("DeleteDiscountByExtId")]
        public async Task<IActionResult> DeleteDiscountByExtId(Guid extId)
        {
            var result = await _mediator.Send(new DeleteDiscountCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
