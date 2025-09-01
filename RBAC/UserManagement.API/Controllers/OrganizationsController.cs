using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Organizations.Commands;
using UserManagement.Application.Organizations.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/organizations")]
    [ApiVersion("1.0")]
    [Tags("Organizations")]
    public class OrganizationsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<OrganizationsController> _logger;

        public OrganizationsController(IMediator mediator, ILogger<OrganizationsController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("GetAllOrganizations")]
        public async Task<ActionResult<ResponseEntity<IEnumerable<Organization>>>> GetAllOrganizations()
        {
            _logger.LogInformation("GetAllOrganizations request received");

            var result = await _mediator.Send(new GetAllOrganizationsQuery());

            _logger.LogInformation("Retrieved {Count} organizations", result?.Result?.Count() ?? 0);

            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetOrganizationByExtId")]
        public async Task<ActionResult<ResponseEntity<Organization?>>> GetByIdOrganizations([FromQuery] Guid extId)
        {
            _logger.LogInformation("GetOrganizationByExtId request received for Id: {ExtId}", extId);

            var result = await _mediator.Send(new GetOrganizationByExtIdQuery { ExtId = extId });

            if (result?.Result == null)
            {
                _logger.LogWarning("No organization found for Id: {ExtId}", extId);
            }
            else
            {
                _logger.LogInformation("Organization retrieved successfully for Id: {ExtId}", extId);
            }

            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreateOrganization")]
        public async Task<ActionResult<ResponseEntity<Guid>>> CreateOrganization([FromBody] CreateOrganizationCommand command)
        {
            _logger.LogInformation("CreateOrganization request received: {@Command}", command);

            var result = await _mediator.Send(command);

            _logger.LogInformation("Organization created successfully with Id: {OrganizationId}", result?.Result);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateOrganizationByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateOrganizationByExtId([FromQuery] Guid extId, [FromBody] UpdateOrganizationCommand command)
        {
            _logger.LogInformation("UpdateOrganizationByExtId request received for Id: {ExtId} with data: {@Command}", extId, command);

            command.ExtId = extId;
            var result = await _mediator.Send(command);

            _logger.LogInformation("Organization updated successfully for Id: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteOrganizationByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteOrganizationByExtId([FromQuery] Guid extId)
        {
            _logger.LogInformation("DeleteOrganizationByExtId request received for Id: {ExtId}", extId);

            var result = await _mediator.Send(new DeleteOrganizationCommand(extId));

            if (result?.Result == true)
                _logger.LogInformation("Organization deleted successfully with Id: {ExtId}", extId);
            else
                _logger.LogWarning("Failed to delete organization with Id: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }
    }
}
