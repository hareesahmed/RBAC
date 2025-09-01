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
            _logger.LogInformation("GetAllMicroservices request received");

            var result = await _mediator.Send(new GetAllMicroservicesQuery());

            _logger.LogInformation("Retrieved {Count} microservices", result?.Result?.Count() ?? 0);

            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetMicroserviceByExtId")]
        public async Task<ActionResult<ResponseEntity<Microservice>>> GetMicroserviceByExtId([FromQuery] Guid extId)
        {
            _logger.LogInformation("GetMicroserviceByExtId request received for Id: {ExtId}", extId);

            var result = await _mediator.Send(new GetMicroserviceByExtIdQuery(extId));

            if (result?.Result == null)
                _logger.LogWarning("No microservice found for Id: {ExtId}", extId);
            else
                _logger.LogInformation("Microservice retrieved successfully for Id: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreateMicroservice")]
        public async Task<ActionResult<ResponseEntity<Guid>>> CreateMicroservice([FromBody] CreateMicroserviceCommand command)
        {
            _logger.LogInformation("CreateMicroservice request received: {@Command}", command);

            var result = await _mediator.Send(command);

            _logger.LogInformation("Microservice created successfully with Id: {MicroserviceId}", result?.Result);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateMicroserviceByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateMicroserviceByExtId([FromQuery] Guid extId, [FromBody] UpdateMicroserviceCommand command)
        {
            _logger.LogInformation("UpdateMicroserviceByExtId request received for Id: {ExtId} with data: {@Command}", extId, command);

            command.ExtId = extId;
            var result = await _mediator.Send(command);

            _logger.LogInformation("Microservice updated successfully for Id: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteMicroserviceByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteMicroserviceByExtId([FromQuery] Guid extId)
        {
            _logger.LogInformation("DeleteMicroserviceByExtId request received for Id: {ExtId}", extId);

            var result = await _mediator.Send(new DeleteMicroserviceCommand(extId));

            if (result?.Result == true)
                _logger.LogInformation("Microservice deleted successfully with Id: {ExtId}", extId);
            else
                _logger.LogWarning("Failed to delete microservice with Id: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }
    }
}
