using Core.Application.Years.Command;
using Core.Application.Years.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Core.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class YearController : ControllerBase
    {
        private readonly IMediator _mediator;

        public YearController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<ResponseEntity<IEnumerable<Year>>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllYearsQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{extId}")]
        public async Task<IActionResult> GetById(Guid extId)
        {
            var response = await _mediator.Send(new GetYearByExtIdQuery(extId));
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateYearCommand command)
        {
            var response = await _mediator.Send(command);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut]
        public async Task<ActionResult<ResponseEntity<bool>>> Update([FromBody] UpdateYearCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{extId}")]
        public async Task<ActionResult<ResponseEntity<bool>>> Delete(Guid extId)
        {
            var result = await _mediator.Send(new DeleteYearCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
