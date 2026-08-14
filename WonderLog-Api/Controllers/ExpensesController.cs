using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WonderLog.Application;
using WonderLog.Application.Dto;
using WonderLog.Domain;

namespace WonderLog_Api.Controllers
{
    [ApiController]
    [Asp.Versioning.ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class ExpensesController : ControllerBase
    {
        IMediator mediator;
        public ExpensesController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await mediator.Send(new ExpenseByIdQuery { Id = id });
            if (result is null)
                return NotFound();
            return Ok(result);
        }

        [HttpGet("by/trip/{tripId}")]
        public async Task<IActionResult> GetByTripId(Guid tripId)
        {
            return Ok(await mediator.Send(new ExpensesByTripIdQuery { TripId = tripId }));
        }

        //[HttpGet("by/dailyentry/{dailyEntryId}")]
        //public async Task<IActionResult> GetByDailyEntryId(Guid dailyEntryId)
        //{
        //    return Ok(await mediator.Send(new ExpensesByDailyEntryIdQuery { DailyEntryId = dailyEntryId }));
        //}

        //[HttpGet("by/destination/{destinationId}")]
        //public async Task<IActionResult> GetByDestinationId(Guid destinationId)
        //{
        //    return Ok(await mediator.Send(new ExpensesByDestinationIdQuery { DestinationId = destinationId }));
        //}

        [HttpGet("byAccountId/{accountId}")]
        public async Task<IActionResult> GetByAccountId(Guid accountId)
        {
            return Ok(await mediator.Send(new ExpensesByAccountIdQuery { Id = accountId }));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Post([FromBody] ExpensesCreateOrUpdateDto expense)
        {
            await mediator.Send(expense.Adapt<CreateExpenseCommand>());
            return Created();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] ExpensesCreateOrUpdateDto expense)
        {
            var command = expense.Adapt<UpdateExpenseCommand>();
            command.Id = id;
            await mediator.Send(command);
            return Ok(expense);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await mediator.Send(new DeleteExpenseCommand { Id = id });
            return NoContent();
        }
    }
}