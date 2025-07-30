using Core.Application.Currencies.Command;
using Core.Application.Currencies.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Core.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CurrencyController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CurrencyController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<ResponseEntity<IEnumerable<Currency>>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllCurrencyQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{extId}")]
        public async Task<IActionResult> GetById(Guid extId)
        {
            var response = await _mediator.Send(new GetCurrencyByExtIdQuery(extId));
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCurrencyCommand command)
        {
            var response = await _mediator.Send(command);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut]
        public async Task<ActionResult<ResponseEntity<bool>>> Update([FromBody] UpdateCurrencyCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{extId}")]
        public async Task<ActionResult<ResponseEntity<bool>>> Delete(Guid extId)
        {
            var result = await _mediator.Send(new DeleteCurrencyCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
