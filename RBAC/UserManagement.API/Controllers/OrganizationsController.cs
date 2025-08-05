using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Organizations.Commands;
using UserManagement.Application.Organizations.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [Route("api/v1/organizations")]
    [ApiController]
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
        public async Task<ActionResult<ResponseEntity<Organization?>>> GetByIdOrganizations([FromQuery] Guid ExtId)
        {
            var result = await _mediator.Send(new GetOrganizationByIdQuery { ExtId = ExtId });
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreateOrganization")]
        public async Task<ActionResult<ResponseEntity<Guid>>> Create([FromBody] CreateOrganizationCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateOrganizationByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateOrganizations([FromQuery] Guid ExtId, [FromBody] UpdateOrganizationCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteOrganizationByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> Delete([FromQuery] Guid ExtId)
        {
            var result = await _mediator.Send(new DeleteOrganizationCommand(ExtId));
            return StatusCode(result.StatusCode, result);
        }
    }
}
