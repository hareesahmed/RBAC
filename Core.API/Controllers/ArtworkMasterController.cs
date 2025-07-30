//using Core.Application.ArtworkMaster.Command;
//using Core.Application.ArtworkMaster.Queries;
//using Core.Domain.Models.Common;
//using Core.Domain.Models.Entity;
//using MediatR;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace Core.API.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class ArtworkMastersController : ControllerBase
//    {
//        private readonly IMediator _mediator;

//        public ArtworkMastersController(IMediator mediator)
//        {
//            _mediator = mediator;
//        }

//        [HttpGet]
//        public async Task<ActionResult<ResponseEntity<IEnumerable<ArtworkMasters>>>> GetAll()
//        {
//            var result = await _mediator.Send(new GetAllArtworkMastersQuery());
//            return StatusCode(result.StatusCode, result);
//        }

//        [HttpGet("{extId}")]
//        public async Task<IActionResult> GetById(Guid extId)
//        {
//            var response = await _mediator.Send(new GetArtworkMasterByExtIdQuery(extId));
//            return StatusCode(response.StatusCode, response);
//        }

//        [HttpPost]
//        public async Task<IActionResult> Create([FromBody] CreateArtworkMasterCommand command)
//        {
//            var response = await _mediator.Send(command);
//            return StatusCode(response.StatusCode, response);
//        }

//        [HttpPut]
//        public async Task<ActionResult<ResponseEntity<bool>>> Update([FromBody] UpdateArtworkMasterCommand command)
//        {
//            var result = await _mediator.Send(command);
//            return StatusCode(result.StatusCode, result);
//        }

//        [HttpDelete("{extId}")]
//        public async Task<ActionResult<ResponseEntity<bool>>> Delete(Guid extId)
//        {
//            var result = await _mediator.Send(new DeleteArtworkMasterCommand { ExtId = extId });
//            return StatusCode(result.StatusCode, result);
//        }
//    }
//}
