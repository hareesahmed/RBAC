using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Microservices.Commands;
using UserManagement.Application.Microservices.Queries;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Tags("Service URL")]
    public class MicroserviceController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<UsersController> _logger;
        public MicroserviceController(IMediator mediator, ILogger<UsersController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllMicroservicesQuery());
            return Ok(result);
        }

        [HttpGet("{ExtId}")]
        public async Task<IActionResult> GetById(Guid ExtId)
        {
            var result = await _mediator.Send(new GetMicroserviceByIdQuery(ExtId));
            if (result == null)
                return NotFound();

            return Ok(result);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMicroserviceCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var id = await _mediator.Send(command);
            return Ok(new { Id = id });
        }

        [HttpPut("{ExtId}")]
        public async Task<IActionResult> Update(Guid ExtId, [FromBody] UpdateMicroserviceCommand command)
        {
            if (ExtId != command.ExtId)
                return BadRequest("Mismatched Microservice ID");

            var result = await _mediator.Send(command);
            return Ok(new { Success = result });
        }

        [HttpDelete("{ExtId}")]
        public async Task<IActionResult> Delete(Guid ExtId)
        {
            var result = await _mediator.Send(new DeleteMicroserviceCommand(ExtId));
            return Ok(new { Success = result });
        }
    }
}
