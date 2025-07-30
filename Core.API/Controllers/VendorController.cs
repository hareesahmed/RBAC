using Core.Application.ShipmentMode.Commands;
using Core.Application.ShipmentMode.Queries;
using Core.Application.Vendor.Commands;
using Core.Application.Vendor.Queries;
using Core.Domain.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Core.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class VendorController : ControllerBase
    {
        private readonly IMediator _mediator;

        public VendorController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllVendors()
        {
            var result = await _mediator.Send(new GetAllVendorQuery());
            return StatusCode(result.StatusCode, result);
        }
        [HttpGet("{extId}")]
        public async Task<IActionResult> GetByIdVendors(Guid extId)
        {
            var result = await _mediator.Send(new GetByIdVendorQuery { ExtId = extId  });
            return StatusCode(result.StatusCode, result);
        }
        [HttpPost]
        public async Task<IActionResult> CreateVendor([FromBody] CreateVendorCommand vendor)
        {
            var result = await _mediator.Send(vendor);
            return StatusCode(result.StatusCode, result);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateVendor([FromBody] UpdateVendorCommand vendor)
        {
            var result =await _mediator.Send(vendor);
            return StatusCode(result.StatusCode, result);
        }
        //[HttpPatch]
        //public async Task<IActionResult> PatchVendor([FromBody] PatchVendorCommand vendor)
        //{
        //    var result = await _mediator.Send(vendor);
        //    return StatusCode(result.StatusCode, result);
        //}
        [HttpDelete("{extId}")]
        public async Task<IActionResult> DeleteVendor(Guid extId)
        {
            var result = await _mediator.Send(new DeleteVendorCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
