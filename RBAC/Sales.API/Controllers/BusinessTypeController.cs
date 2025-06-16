using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sales.Application.BusinessTypes.Command;
using Sales.Application.BusinessTypes.Queries;
using Sales.Domain.Models.Entity;
using UserManagement.Domain.Models.Common;

namespace Sales.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BusinessTypeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BusinessTypeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<ResponseEntity<IEnumerable<BusinessType>>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllBusinessTypesQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _mediator.Send(new GetBusinessTypeByIdQuery(id));
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBusinessTypeCommand command)
        {
            var response = await _mediator.Send(command);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut]
        public async Task<ActionResult<ResponseEntity<bool>>> Update([FromBody] UpdateBusinessTypeCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ResponseEntity<bool>>> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteBusinessTypeCommand { Id = id });
            return StatusCode(result.StatusCode, result);
        }
    }
}
