using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Organizations.Commands;
using UserManagement.Application.Organizations.Queries;
using UserManagement.Domain.Models.Entity;
using System.Net;

namespace UserManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrganizationsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<UsersController> _logger;

        public OrganizationsController(IMediator mediator, ILogger<UsersController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }



        [HttpGet]
        public async Task<IActionResult> GetAllOrganizations()
        {
            var list = await _mediator.Send(new GetAllOrganizationsQuery());
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdOrganizations(Guid id)
        {
            var organization = await _mediator.Send(new GetOrganizationByIdQuery { Id = id });
            return organization == null ? NotFound($"Organization with ID '{id}' not found.") : Ok(organization);
        }
        [HttpPost]
        public async Task<IActionResult> CreateOrganizations([FromBody] CreateOrganizationCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetByIdOrganizations), new { id }, new { Message = "Organizations Created Successfully.", Id = id });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrganizations(Guid id, [FromBody] UpdateOrganizationCommand command)
        {
            if (id != command.Id) return BadRequest("Mismatched ID");
            var result = await _mediator.Send(command);
            return result ? Ok("Organizations Updated Successfully") : NotFound("Organizations not Found");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrganizations(Guid id)
        {
            var result = await _mediator.Send(new DeleteOrganizationCommand { Id = id });
            return result ? Ok("Organizations Deleted Successfully") : NotFound("Organizations not Found");
        }

    
    }
}

