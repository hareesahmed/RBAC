using Core.Application.Discount.Commands;
using Core.Application.Discount.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Core.API.Controllers
{
 
    [Route("api/v1/[controller]")]
    [ApiController]
    public class DiscountController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DiscountController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{extId}")]
        public async Task<IActionResult> GetDiscountById(Guid extId)
        {
            var result = await _mediator.Send(new GetDiscountByIdQuery { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDiscounts()
        {
            var result = await _mediator.Send(new GetAllDiscountsQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDiscount([FromBody] CreateDiscountCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateDiscount([FromBody] UpdateDiscountCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{extId}")]
        public async Task<IActionResult> DeleteDiscount(Guid extId)
        {
            var result = await _mediator.Send(new DeleteDiscountCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
