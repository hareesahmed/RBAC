using Core.Application.Contact.Command;
using Core.Application.Contact.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Core.API.Controllers
{
    [ApiController]
    [Route("api/v1/contacts")]
    [Tags("Contacts")]
    public class ContactsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ContactsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAllContacts")]
        public async Task<ActionResult<ResponseEntity<IEnumerable<Contacts>>>> GetAllContacts()
        {
            var result = await _mediator.Send(new GetAllContactQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetContactsByExtId")]
        public async Task<IActionResult> GetContactsByExtId(Guid extId)
        {
            var response = await _mediator.Send(new GetContactByExtIdQuery(extId));
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("CreateContacts")]
        public async Task<IActionResult> CreateContacts([FromBody] CreateContactCommand command)
        {
            var response = await _mediator.Send(command);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("UpdateContactsByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateContactsByExtId([FromBody] UpdateContactCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteContactsByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteContactsByExtId(Guid extId)
        {
            var result = await _mediator.Send(new DeleteContactCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
