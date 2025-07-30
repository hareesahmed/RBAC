using Core.Application.BusinessTypes.Command;
using Core.Application.BusinessTypes.Queries;
using Core.Application.Cities.Command;
using Core.Application.Cities.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Core.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CityController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<ResponseEntity<IEnumerable<City>>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllCitiesQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{extId}")]
        public async Task<IActionResult> GetById(Guid extId)
        {
            var response = await _mediator.Send(new GetCityByIdQuery(extId));
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCityCommand command)
        {
            var response = await _mediator.Send(command);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut]
        public async Task<ActionResult<ResponseEntity<bool>>> Update([FromBody] UpdateCityCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{extId}")]
        public async Task<ActionResult<ResponseEntity<bool>>> Delete(Guid extId)
        {
            var result = await _mediator.Send(new DeleteCityCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
