using Core.Application.Vendor.Commands;
using Core.Application.Vendor.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Core.API.Controllers
{
    [ApiController]
    [Route("api/v1/vendor")]
    [Tags("Vendor")]
    public class VendorController : ControllerBase
    {
        private readonly IMediator _mediator;
        public VendorController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet("GetAllVendors")]
        public async Task<IActionResult> GetAllVendors()
        {
            var result = await _mediator.Send(new GetAllVendorQuery());
            return StatusCode(result.StatusCode, result);
        }
        [HttpGet("GetVendorsByExtId")]
        public async Task<IActionResult> GetVendorsByExtId(Guid extId)
        {
            var result = await _mediator.Send(new GetVendorByExtIdQuery { ExtId = extId  });
            return StatusCode(result.StatusCode, result);
        }
        [HttpPost("CreateVendors")]
        public async Task<IActionResult> CreateVendors([FromBody] CreateVendorCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }
        [HttpPut("UpdateVendorsByExtId")]
        public async Task<IActionResult> UpdateVendorsByExtId([FromBody] UpdateVendorCommand command)
        {
            var result =await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }
        //[HttpPatch]
        //public async Task<IActionResult> PatchVendor([FromBody] PatchVendorCommand vendor)
        //{
        //    var result = await _mediator.Send(vendor);
        //    return StatusCode(result.StatusCode, result);
        //}
        [HttpDelete("DeleteVendorsByExtId")]
        public async Task<IActionResult> DeleteVendorsByExtId(Guid extId)
        {
            var result = await _mediator.Send(new DeleteVendorCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
