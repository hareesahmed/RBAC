using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sales.Application.BusinessTypes.Command;
using Sales.Application.BusinessTypes.Queries;
using Sales.Application.PriceRange.Command;
using Sales.Application.PriceRange.Queries;
using Sales.Domain.Models.Entity;
using UserManagement.Domain.Models.Common;

namespace Sales.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PriceRangeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PriceRangeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<ResponseEntity<IEnumerable<PriceRanges>>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllPriceRangesQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _mediator.Send(new GetPriceRangeByIdQuery(id));
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePriceRangeCommand command)
        {
            var response = await _mediator.Send(command);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("price-range")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdatePriceRange([FromBody] UpdatePriceRangeCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("price-range/{id}")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeletePriceRange(int id)
        {
            var result = await _mediator.Send(new DeletePriceRangeCommand { Id = id });
            return StatusCode(result.StatusCode, result);
        }

    }
}
