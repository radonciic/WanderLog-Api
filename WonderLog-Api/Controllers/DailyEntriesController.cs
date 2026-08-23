using Mapster;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using WonderLog.Application;
using WonderLog.Application.Dto;
using WonderLog.Application.Services;
using WonderLog.Application.Trips.Command;
using WonderLog.Domain;
using SixLabors.ImageSharp.Processing;

namespace WonderLog_Api.Controllers
{
    [ApiController]
    [Asp.Versioning.ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class DailyEntryController : ControllerBase
    {
        IMediator mediator;
        private readonly IPhotoProcessingService photoProcessingService;
        private readonly IWebHostEnvironment webHostEnvironment;

        public DailyEntryController(IMediator mediator, IPhotoProcessingService photoProcessingService, IWebHostEnvironment webHostEnvironment)
        {
            this.mediator = mediator;
            this.photoProcessingService = photoProcessingService;
            this.webHostEnvironment = webHostEnvironment;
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
        [HttpPost("{id}/photos")]
        public async Task<IActionResult> UploadPhoto(Guid id, IFormFile file)
        {
            if (file is null || file.Length == 0)
                return BadRequest("Fajl nije prosleđen.");

            await using var stream = file.OpenReadStream();
            var photo = await photoProcessingService.ProcessAndSaveAsync(stream, file.FileName);

            var result = await mediator.Send(new AddDailyEntryPhotoCommand { DailyEntryId = id, Photo = photo });
            if (!result)
                return NotFound();

            return Ok(photo);
        }

        [HttpGet("photos/{fileName}")]
        public async Task<IActionResult> GetPhoto(string fileName)
        {
            var filePath = Path.Combine(webHostEnvironment.ContentRootPath, "uploads", "photos", fileName);
            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var deviceInfo = HttpContext.Items["DeviceInfo"] as WonderLog_Api.Middleware.DeviceInfo;

            int? targetWidth = deviceInfo?.DeviceType switch
            {
                WonderLog_Api.Middleware.DeviceType.Mobile => 480,
                WonderLog_Api.Middleware.DeviceType.Tablet => 800,
                _ => null
            };

            using var image = await SixLabors.ImageSharp.Image.LoadAsync(filePath);

            if (targetWidth.HasValue && image.Width > targetWidth.Value)
            {
                var ratio = (double)targetWidth.Value / image.Width;
                var targetHeight = (int)(image.Height * ratio);
                image.Mutate(x => x.Resize(targetWidth.Value, targetHeight));
            }

            var outputStream = new MemoryStream();
            await image.SaveAsJpegAsync(outputStream);
            outputStream.Position = 0;

            return File(outputStream, "image/jpeg");
        }

        [HttpDelete("{id}/photos/{fileName}")]
        public async Task<IActionResult> DeletePhoto(Guid id, string fileName)
        {
            var result = await mediator.Send(new RemoveDailyEntryPhotoCommand { DailyEntryId = id, FileName = fileName });
            if (!result)
                return NotFound();

            var filePath = Path.Combine(webHostEnvironment.ContentRootPath, "uploads", "photos", fileName);
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);

            return NoContent();
        }

    }
}