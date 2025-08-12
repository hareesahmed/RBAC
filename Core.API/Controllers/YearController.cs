using Core.Application.Years.Command;
using Core.Application.Years.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Core.API.Controllers
{
    [ApiController]
    [Route("api/v1/year")]
    [Tags("Year")]
    public class YearController : ControllerBase
    {
        private readonly IMediator _mediator;
        public YearController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAllYear")]
        public async Task<ActionResult<ResponseEntity<IEnumerable<Year>>>> GetAllYear()
        {
            var result = await _mediator.Send(new GetAllYearsQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetYearByExtId")]
        public async Task<IActionResult> GetYearByExtId(Guid extId)
        {
            var response = await _mediator.Send(new GetYearByExtIdQuery(extId));
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("CreateYear")]
        public async Task<IActionResult> CreateYear([FromBody] CreateYearCommand command)
        {
            var response = await _mediator.Send(command);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("UpdateYearByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateYearByExtId([FromBody] UpdateYearCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteYearByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteYearByExtId(Guid extId)
        {
            var result = await _mediator.Send(new DeleteYearCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
