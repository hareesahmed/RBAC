using Core.Application.Contact.Command;
using Core.Application.Contact.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Core.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ContactsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<ResponseEntity<IEnumerable<Contacts>>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllContactQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{extId}")]
        public async Task<IActionResult> GetById(Guid extId)
        {
            var response = await _mediator.Send(new GetContactByIdQuery(extId));
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateContactCommand command)
        {
            var response = await _mediator.Send(command);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut]
        public async Task<ActionResult<ResponseEntity<bool>>> Update([FromBody] UpdateContactCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{extId}")]
        public async Task<ActionResult<ResponseEntity<bool>>> Delete(Guid extId)
        {
            var result = await _mediator.Send(new DeleteContactCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
