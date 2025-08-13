using Core.Application.PriceType.Commands;
using Core.Application.PriceType.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Core.API.Controllers
{
    [Route("api/v1/pricetype")]
    [ApiController]
    [Tags("Price Type")]
    public class PriceTypeController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PriceTypeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAllPriceType")]
        public async Task<IActionResult> GetAllPriceType()
        {
            var result = await _mediator.Send(new GetAllPriceTypeQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetPriceTypeByExtId")]
        public async Task<IActionResult> GetPriceTypeByExtId(Guid extId)
        {
            var result = await _mediator.Send(new GetPriceTypeByExtIdQuery { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
        [HttpPost("CreatePriceType")]
        public async Task<IActionResult> CreatePriceType([FromBody] CreatePriceTypeCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdatePriceTypeByExtId")]
        public async Task<IActionResult> UpdatePriceTypeByExtId([FromBody] UpdatePriceTypeCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeletePriceTypeByExtId")]
        public async Task<IActionResult> DeletePriceTypeByExtId(Guid extId)
        {
            var result = await _mediator.Send(new DeletePriceTypeCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }

    }
}
