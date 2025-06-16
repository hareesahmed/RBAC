using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sales.Application.EnquiryTypes.Command;
using Sales.Application.EnquiryTypes.Queries;
using UserManagement.Domain.Models.Common;

namespace Sales.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnquiryTypesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EnquiryTypesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("enquiry-types")]
        public async Task<IActionResult> GetAllEnquiryTypes()
        {
            var result = await _mediator.Send(new GetAllEnquiryTypesQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetEnquiryTypeByIdQuery(id));
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateEnquiryTypeCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(new
            {
                message = "Enquiry Types created successfully.",
                id = id
            });
        }
        [HttpPut]
        public async Task<ActionResult<ResponseEntity<bool>>> Update([FromBody] UpdateEnquiryTypeCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ResponseEntity<bool>>> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteEnquiryTypeCommand { Id = id });
            return StatusCode(result.StatusCode, result);
        }
    }
}
