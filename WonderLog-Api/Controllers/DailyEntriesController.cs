using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WonderLog.Application;
using WonderLog.Application.Dto;
using WonderLog.Application.Trips.Command;
using WonderLog.Domain;

namespace WonderLog_Api.Controllers
{
    [ApiController]
    [Asp.Versioning.ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class DailyEntryController : ControllerBase
    {
        IMediator mediator;

        public DailyEntryController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Post([FromBody] DailyEntryCreateOrUpdateDto dailyEntry)
        {
            await mediator.Send(dailyEntry.Adapt<CreateDailyEntryCommand>());
            return Created();
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await mediator.Send(new DailyEntryQuery()));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var result = await mediator.Send(new DailyEntryByIdQuery { Id = Guid.Parse(id) });
            if (result is null)
                return NotFound();
            return Ok(result);
        }

        [HttpGet("byTripId/{tripId}")]
        public async Task<IActionResult> GetByTripId(Guid tripId)
        {
            return Ok(await mediator.Send(new DailyEntriesByTripIdQuery { TripId = tripId }));
        }

        [HttpGet("byAccountId/{accountId}")]
        public async Task<IActionResult> GetByAccountId(Guid accountId)
        {
            return Ok(await mediator.Send(new DailyEntriesByAccountIdQuery { Id = accountId }));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] DailyEntryCreateOrUpdateDto dailyEntry)
        {
            var command = dailyEntry.Adapt<UpdateDailyEntryCommand>();
            command.Id = id;
            await mediator.Send(command);
            return Ok(dailyEntry);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await mediator.Send(new DeleteDailyEntryCommand { Id = id });
            return NoContent();
        }
    }
}