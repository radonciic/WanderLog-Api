using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using WonderLog.Application;
using WonderLog.Application.Dto;
using WonderLog.Application.Trips.Command;
using WonderLog.Application.Trips.Query;
using WonderLog.Domain;



namespace WonderLog_Api.Controllers
{
    [ApiController]
    [Asp.Versioning.ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class TripController : ControllerBase
    {
        IMediator mediator;
        public TripController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var result = await mediator.Send(new TripByIdQuery{ Id = Guid.Parse(id) });
            if (result is null)
                return NotFound();
            return Ok(result);
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Post([FromBody] TripCreateOrUpdateDto trip)
        {
          //  await tripRepository.CreateTripAsync(command.Adapt<Trip>());
            await mediator.Send(trip.Adapt<CreateTripCommand>());
            return Created();
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await mediator.Send(new TripQuery()));

        }
        [HttpGet("feed")]
        public async Task<IActionResult> GetFeed()
        {
            return Ok(await mediator.Send(new TripFeedQuery()));

        }
        [HttpGet("by/account/{accountId}")]
        public async Task<IActionResult> GetByAccountId(Guid accountId)
        {
            return Ok(await mediator.Send(new TripByAccountIdQuery{Id = accountId}));

        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] TripCreateOrUpdateDto trip)
        {
            var command = trip.Adapt<UpdateTripCommand>();
            command.Id = id;
            await mediator.Send(command);
            return Ok(trip);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await mediator.Send(
                new DeleteTripCommand
                {
                    Id = id
                });

            return NoContent();
        }
    }
}