using Core.Application.Currencies.Command;
using Core.Application.Currencies.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Core.API.Controllers
{
    [ApiController]  
    [Route("api/v1/currency")]
    [Tags("Currency")]
    public class CurrencyController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CurrencyController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAllCurrency")]
        public async Task<ActionResult<ResponseEntity<IEnumerable<Currency>>>> GetAllCurrency()
        {
            var result = await _mediator.Send(new GetAllCurrencyQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetCurrencyByExtId")]
        public async Task<IActionResult> GetCurrencyByExtId(Guid extId)
        {
            var result = await _mediator.Send(new GetCurrencyByExtIdQuery(extId));
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreateCurrency")]
        public async Task<IActionResult> CreateCurrency([FromBody] CreateCurrencyCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateCurrencyByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateCurrencyByExtId([FromBody] UpdateCurrencyCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteCurrencyByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteCurrencyByExtId(Guid extId)
        {
            var result = await _mediator.Send(new DeleteCurrencyCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
