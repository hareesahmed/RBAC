using Core.Application.Countries.Command;
using Core.Application.Countries.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Core.API.Controllers
{
    [ApiController]
    [Route("api/v1/country")]
    [Tags("Country")]
    public class CountryController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CountryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAllCountry")]
        public async Task<ActionResult<ResponseEntity<IEnumerable<Country>>>> GetAllCountry()
        {
            var result = await _mediator.Send(new GetAllCountryQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetCountryByExtId")]
        public async Task<IActionResult> GetCountryByExtId(Guid extId)
        {
            var response = await _mediator.Send(new GetCountryByExtIdQuery(extId));
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("CreateCountry")]
        public async Task<IActionResult> CreateCountry([FromBody] CreateCountryCommand command)
        {
            var response = await _mediator.Send(command);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("UpdateCountryByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateCountryByExtId([FromBody] UpdateCountryCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteCountryByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteCountryByExtId(Guid extId)
        {
            var result = await _mediator.Send(new DeleteCountryCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
