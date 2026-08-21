using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WonderLog.Application;
using WonderLog_Api.Middleware;
namespace WonderLog_Api.Controllers
{
    [ApiController]
    [Asp.Versioning.ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class CommentController : ControllerBase
    {
        IMediator mediator;
        public CommentController(IMediator mediator)
        {
            this.mediator = mediator;
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await mediator.Send(new CommentByIdQuery { Id = id });
            if (result is null)
                return NotFound();
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await mediator.Send(new CommentQuery()));
        }
        [HttpGet("by/account/{accountId}")]
        public async Task<IActionResult> GetByAccountId(Guid accountId)
        {
            return Ok(await mediator.Send(new CommentByAccountIdQuery { Id = accountId }));
        }
        [HttpGet("by/trip/{tripId}")]
        public async Task<IActionResult> GetByTripId(Guid tripId)
        {
            return Ok(await mediator.Send(new CommentByTripIdQuery { Id = tripId }));
        }
        [HttpPost]
        [BlockUnknownBots]
        public async Task<IActionResult> Post([FromBody] CommentCreateOrUpdateDto comment)
        {
            await mediator.Send(comment.Adapt<CreateCommentCommand>());
            return Created();
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] CommentCreateOrUpdateDto comment)
        {
            var command = comment.Adapt<UpdateCommentCommand>();
            command.Id = id;
            await mediator.Send(command);
            return Ok(comment);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await mediator.Send(
                new DeleteCommentCommand
                {
                    Id = id
                });
            return NoContent();
        }
    }
}