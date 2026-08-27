using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WonderLog.Application;

using WonderLog.Application.Dto;
using WonderLog_Api.Middleware;


namespace WonderLog_Api.Controllers
{
    [ApiController]
    [Asp.Versioning.ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/account")]
    public class AccountController : ControllerBase
    {
        IMediator mediator;

        public AccountController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await mediator.Send(new AccountQuery()));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var result = await mediator.Send(new AccountByIdQuery { Id = Guid.Parse(id) });
            if (result is null)
                return NotFound();
            return Ok(result);
        }

        //[HttpGet("by/email/{email}")]
        //public async Task<IActionResult> GetByEmail(string email)
        //{
        //    var result = await mediator.Send(new AccountByEmailQuery { Email = email });
        //    if (result is null)
        //        return NotFound();
        //    return Ok(result);
        //}

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] UpdateAccountCommand account)
        {
            account.Id = id;
            await mediator.Send(account);
            return Ok(account);
        }

        [HttpPost("auth")]
        [BlockUnknownBots]
        public async Task<IActionResult> Login([FromBody] LoginQuery login, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(login);

            return Ok(res);
        }

        [HttpPost("registration")]
        [BlockUnknownBots]
        public async Task<IActionResult> Registration([FromBody] RegistrationDto dto)
        {
            var command = dto.Adapt<RegistrationCommand>();
            var result = await mediator.Send(command);
            if (!result)
                return Problem(detail: "Korisnik sa ovim emailom već postoji.", statusCode: StatusCodes.Status400BadRequest);
            return Ok(new { IsSuccess = true });
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await mediator.Send(new DeleteAccountCommand { Id = id });
            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateAccountCommand account)
        {
            await mediator.Send(account);
            return Created();
        }
    }
}
