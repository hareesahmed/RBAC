using Core.Application.PriceType.Commands;
using Core.Application.PriceType.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Core.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class PriceTypeController : ControllerBase
    {
            private readonly IMediator _mediator;

            public PriceTypeController(IMediator mediator)
            {
                _mediator = mediator;
            }

        //[HttpGet("{extId}")]
        //public async Task<IActionResult> GetByIdPriceType(Guid extId)
        //{
        //    var result = await _mediator.Send(new GetPriceTypeByIdQuery { ExtId = extId });
        //    return StatusCode(result.StatusCode, result);
        //}

        //[HttpGet]
        //public async Task<IActionResult> GetAllPriceType()
        //{
        //    var result = await _mediator.Send(new GetAllPriceTypesQuery());
        //    return StatusCode(result.StatusCode, result);
        //}

        //[HttpPost]
        //public async Task<IActionResult> CreatePriceType([FromBody] CreatePriceTypeCommand command)
        //{
        //    var result = await _mediator.Send(command);
        //    return StatusCode(result.StatusCode, result);
        //}

        //[HttpPut]
        //public async Task<IActionResult> UpdatePriceType([FromBody] UpdatePriceTypeCommand command)
        //{
        //    var result = await _mediator.Send(command);
        //    return StatusCode(result.StatusCode, result);
        //}

        //[HttpDelete("{extId}")]
        //public async Task<IActionResult> DeletePriceType(Guid extId)
        //{
        //    var result = await _mediator.Send(new DeletePriceTypeCommand { ExtId = extId });
        //    return StatusCode(result.StatusCode, result);
        //}

    }
}
