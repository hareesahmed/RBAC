using Core.Application.Cities.Command;
using Core.Application.Cities.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Core.API.Controllers
{
    [ApiController]
    [Route("api/v1/city")]
    [Tags("City")]
    public class CityController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CityController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAllCity")]
        public async Task<ActionResult<ResponseEntity<IEnumerable<City>>>> GetAllCity()
        {
            var result = await _mediator.Send(new GetAllCitiesQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetCityByExtId")]
        public async Task<IActionResult> GetCityByExtId(Guid extId)
        {
            var response = await _mediator.Send(new GetCityByExtIdQuery(extId));
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("CreateCity")]
        public async Task<IActionResult> CreateCity([FromBody] CreateCityCommand command)
        {
            var response = await _mediator.Send(command);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("UpdateCityByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateCityByExtId([FromBody] UpdateCityCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteCityByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteCityByExtId(Guid extId)
        {
            var result = await _mediator.Send(new DeleteCityCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
