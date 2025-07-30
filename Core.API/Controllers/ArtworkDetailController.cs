//using Core.Application.ArtworkDetail.Queries;
//using Core.Application.ArtworkDetail.Command;
//using Core.Domain.Models.Common;
//using Core.Domain.Models.Entity;
//using MediatR;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace Core.API.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class ArtworkDetailController : ControllerBase
//    {
//        private readonly IMediator _mediator;

//        public ArtworkDetailController(IMediator mediator)
//        {
//            _mediator = mediator;
//        }

//        [HttpGet]
//        public async Task<ActionResult<ResponseEntity<IEnumerable<ArtworkDetails>>>> GetAll()
//        {
//            var result = await _mediator.Send(new GetAllArtworkDetailsQuery());
//            return StatusCode(result.StatusCode, result);
//        }

//        [HttpGet("{extId}")]
//        public async Task<IActionResult> GetById(Guid extId)
//        {
//            var response = await _mediator.Send(new GetArtworkDetailByExtIdQuery(extId));
//            return StatusCode(response.StatusCode, response);
//        }

//        [HttpPost]
//        public async Task<IActionResult> Create([FromBody] CreateArtworkDetailCommand command)
//        {
//            var response = await _mediator.Send(command);
//            return StatusCode(response.StatusCode, response);
//        }

//        [HttpPut]
//        public async Task<ActionResult<ResponseEntity<bool>>> Update([FromBody] UpdateArtworkDetailCommand command)
//        {
//            var result = await _mediator.Send(command);
//            return StatusCode(result.StatusCode, result);
//        }

//        [HttpDelete("{extId}")]
//        public async Task<ActionResult<ResponseEntity<bool>>> Delete(Guid extId)
//        {
//            var result = await _mediator.Send(new DeleteArtworkDetailCommand { ExtId = extId });
//            return StatusCode(result.StatusCode, result);
//        }
//    }
//}
