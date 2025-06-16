using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sales.Application.SalesType.Command;
using Sales.Application.SalesType.Queries;
using Sales.Domain.Models.Entity;
using UserManagement.Domain.Models.Common;

namespace Sales.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesTypesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SalesTypesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<ResponseEntity<IEnumerable<SalesTypes>>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllSalesTypesQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseEntity<PriceRanges>>> GetById(int id)
        {
            var response = await _mediator.Send(new GetSalesTypeByIdQuery(id));
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost]
        public async Task<ActionResult<ResponseEntity<int>>> Create(CreateSalesTypeCommand command)
        {
            var response = await _mediator.Send(command);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("sales-type")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateSalesType([FromBody] UpdateSalesTypeCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("sales-type/{id}")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteSalesType(int id)
        {
            var result = await _mediator.Send(new DeleteSalesTypeCommand { Id = id });
            return StatusCode(result.StatusCode, result);
        }
    }
}
