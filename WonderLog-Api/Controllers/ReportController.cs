using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WonderLog.Application;
using WonderLog_Api.Middleware;

namespace WonderLog.Api.Controllers
{
    [ApiController]
    [Asp.Versioning.ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class ReportController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        [BlockUnknownBots]
        public async Task<IActionResult> CreateReport([FromBody] ReportCreateOrUpdateDto dto)
        {
            var command = dto.Adapt<CreateReportCommand>();
            var result = await mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("pending")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPendingReports()
        {
            return Ok(await mediator.Send(new GetPendingReportsQuery()));
        }

        [HttpPut("status/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateReportStatusCommand command)
        {
            command.Id = id;
            return Ok(await mediator.Send(command));
        }
    }
}