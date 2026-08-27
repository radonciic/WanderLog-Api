using Mapster;
using MediatR;
using Microsoft.Extensions.Logging;
using WonderLog.Application;
using WonderLog.Application.Dto;
using WonderLog.Application.Services;
using WonderLog.Domain;


public class RegistrationCommand : IRequest<bool>
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string ConfirmPassword { get; set; }
}

public class RegistrationCommandHandler(IUnitOfWork unitOfWork, IMailService mailService, ILogger<RegistrationCommandHandler> logger) : IRequestHandler<RegistrationCommand, bool>
{
    public async Task<bool> Handle(RegistrationCommand request, CancellationToken cancellationToken)
    {
        var existing = await unitOfWork.Accounts.GetAccountByEmailAsync(request.Email);
        if (existing != null)
            return false;

        var command = new CreateAccountCommand
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PasswordHash = request.Password,
            Role = "User"
        };
        var item = command.Adapt<Account>();
        await unitOfWork.Accounts.CreateAccountAsync(item);

        //try
        //{
        //    var sendMail = new MailDto
        //    {
        //        ToEmail = request.Email,
        //        Subject = "Welcome to WonderLog",
        //        Body = $"Hello {request.FirstName},\n\nThank you for registering!\n\nBest regards,\nThe WonderLog Team"
        //    };
        //    await mailService.SendEmailAsync(sendMail);
        //}
        //catch (Exception ex)
        //{
        //    logger.LogWarning(ex, "Slanje welcome email-a nije uspelo za {Email}, ali je nalog uspešno kreiran.", request.Email);
        //}
        logger.LogWarning("vrati true");
        return true;
    }
}