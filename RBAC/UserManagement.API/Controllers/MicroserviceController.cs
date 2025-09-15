using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Microservices.Commands;
using UserManagement.Application.Microservices.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/microservices")]
    [ApiVersion("1.0")]
    [Tags("Service URL")]
    public class MicroserviceController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<MicroserviceController> _logger;

        public MicroserviceController(IMediator mediator, ILogger<MicroserviceController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("GetAllMicroservices")]
        public async Task<ActionResult<ResponseEntity<IEnumerable<Microservice>>>> GetAllMicroservices()
        {
            var result = await _mediator.Send(new GetAllMicroservicesQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetMicroserviceByExtId")]
        public async Task<ActionResult<ResponseEntity<Microservice>>> GetMicroserviceByExtId([FromQuery] Guid extId)
        {
            var result = await _mediator.Send(new GetMicroserviceByExtIdQuery(extId));
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreateMicroservice")]
        public async Task<ActionResult<ResponseEntity<Guid>>> CreateMicroservice([FromBody] CreateMicroserviceCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateMicroserviceByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateMicroserviceByExtId([FromQuery] Guid extId, [FromBody] UpdateMicroserviceCommand command)
        {
            command.ExtId = extId;
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteMicroserviceByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteMicroserviceByExtId([FromQuery] Guid extId)
        {
            var result = await _mediator.Send(new DeleteMicroserviceCommand(extId));
            return StatusCode(result.StatusCode, result);
        }
    }
}
