using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WonderLog.Application;

namespace WonderLog_Api.Controllers
{
    [ApiController]
    [Asp.Versioning.ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class LikeController : ControllerBase
    {
        IMediator mediator;
        public LikeController(IMediator mediator)
        {
            this.mediator = mediator;
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await mediator.Send(new LikeByIdQuery { Id = id });
            if (result is null)
                return NotFound();
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await mediator.Send(new LikeQuery()));
        }

        [HttpGet("by/account/{accountId}")]
        public async Task<IActionResult> GetByAccountId(Guid accountId)
        {
            return Ok(await mediator.Send(new LikeByAccountIdQuery { Id = accountId }));
        }

        [HttpGet("by/trip/{tripId}")]
        public async Task<IActionResult> GetByTripId(Guid tripId)
        {
            return Ok(await mediator.Send(new LikeByTripIdQuery { Id = tripId }));
        }

        //[HttpGet("status")]
        //public async Task<IActionResult> GetLikeStatus([FromQuery] Guid accountId, [FromQuery] Guid tripId)
        //{
        //    return Ok(await mediator.Send(new HasAccountLikedTripQuery { AccountId = accountId, TripId = tripId }));
        //}

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] LikeCreateOrUpdateDto like)
        {
            var newId = await mediator.Send(like.Adapt<CreateLikeCommand>());
            return Created(string.Empty, newId);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await mediator.Send(
                new DeleteLikeCommand
                {
                    Id = id
                });
            return NoContent();
        }
    }
}
