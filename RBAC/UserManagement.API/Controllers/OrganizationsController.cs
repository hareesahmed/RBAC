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
            var result = await _mediator.Send(new GetAllOrganizationsQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetOrganizationByExtId")]
        public async Task<ActionResult<ResponseEntity<Organization?>>> GetByIdOrganizations([FromQuery] Guid extId)
        {
            var result = await _mediator.Send(new GetOrganizationByExtIdQuery { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreateOrganization")]
        public async Task<ActionResult<ResponseEntity<Guid>>> CreateOrganization([FromBody] CreateOrganizationCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateOrganizationByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateOrganizationByExtId([FromQuery] Guid extId, [FromBody] UpdateOrganizationCommand command)
        {
            command.ExtId = extId;
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteOrganizationByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteOrganizationByExtId([FromQuery] Guid extId)
        {
            var result = await _mediator.Send(new DeleteOrganizationCommand(extId));
            return StatusCode(result.StatusCode, result);
        }
    }
}
