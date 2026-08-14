using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using WonderLog.Application;
using WonderLog.Application.Dto;
using WonderLog.Application.Itinerary.Command;
using WonderLog.Application.Trips.Query;
using WonderLog.Domain;


namespace WonderLog_Api.Controllers
{

    [ApiController]
    [Asp.Versioning.ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class ItineraryController : ControllerBase
    {
        IMediator mediator;
      
        public ItineraryController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Post([FromBody] ItineraryCreateOrUpdateDto itineraryDto)
        {
            //  await tripRepository.CreateTripAsync(command.Adapt<Trip>());
            await mediator.Send(itineraryDto.Adapt<CreateItineraryItemsCommand>());
            return Created();
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await mediator.Send(new ItineraryItemsQuery()));

        }

        [HttpGet("byDestinationId/{destinationId}")]
        public async Task<IActionResult> GetByDestinationId(Guid destinationId)
        {
            return Ok(await mediator.Send(new ItineraryItemsByDestinationIdQuery { DestinationId = destinationId }));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await mediator.Send(
                new DeleteItineraryItemsCommand
                {
                    Id = id
                });

            return NoContent();
        }

        [HttpGet("byTripId/{tripId}")]
        public async Task<IActionResult> GetByTripId(Guid tripId)
        {
            var result = await mediator.Send(new ItineraryItemsByTripIdQuery { TripId = tripId });
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await mediator.Send(new ItineraryItemByIdQuery { Id = id });
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] ItineraryCreateOrUpdateDto itineraryDto)
        {
            itineraryDto.Id = id;
            await mediator.Send(itineraryDto.Adapt<UpdateItineraryItemsCommand>());
            return Ok();
        }
    }
}
