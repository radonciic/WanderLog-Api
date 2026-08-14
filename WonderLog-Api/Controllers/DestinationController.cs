using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using WonderLog.Application;
using WonderLog.Application.Dto;
using WonderLog.Application.Trips.Command;
using WonderLog.Application.Trips.Query;
using WonderLog.Domain;
using WonderLog.Persistance;
namespace WonderLog_Api.Controllers
{
    [ApiController]
    [Asp.Versioning.ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class DestinationController : ControllerBase
    {
        IMediator mediator;

        public DestinationController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Post([FromBody] DestinationCreateOrUpdateDto destination)
        {
            await mediator.Send(destination.Adapt<CreateDestinationCommand>());
            return Created();
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await mediator.Send(new DestinationQuery()));
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var result = await mediator.Send(new DestinationByIdQuery { Id = Guid.Parse(id) });
            if (result is null)
                return NotFound();
            return Ok(result);
        }
        [HttpGet("byTripId/{tripId}")]
        public async Task<IActionResult> GetByTripId(Guid tripId)
        {
            return Ok(await mediator.Send(new DestinationByTripIdQuery { TripId = tripId }));
        }
        [HttpGet("by/accountId/{accountId}")]
        public async Task<IActionResult> GetByAccountId(Guid accountId)
        {
            return Ok(await mediator.Send(new DestinationByAccountIdQuery { Id = accountId }));
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] DestinationCreateOrUpdateDto destination)
        {
            var command = destination.Adapt<UpdateDestinationCommand>();
            command.Id = id;
            await mediator.Send(command);
            return Ok(destination);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await mediator.Send(
                new DeleteDestinationCommand
                {
                    Id = id
                });
            return NoContent();
        }
    }
}