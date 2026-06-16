using Mapster;
using MediatR;
using WonderLog.Application;
using WonderLog.Application.Dto;
using WonderLog.Application.Services.Interfaces;
using WonderLog.Domain;

public class RegistrationCommand : IRequest<bool>
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string ConfirmPassword { get; set; }
}

public class RegistrationCommandHandler(IUnitOfWork unitOfWork, IMailService mailService): IRequestHandler<RegistrationCommand, bool>
{
    public async Task<bool> Handle(RegistrationCommand request, CancellationToken cancellationToken)
    {
        // Proveri da li user vec postoji
        var existing = await unitOfWork.Accounts.GetAccountByEmailAsync(request.Email);
        if (existing != null)
            return false;

       

        var command = new CreateAccountCommand
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PasswordHash = request.Password,
            Role = "User" // default role
        };

        var item = command.Adapt<Account>();
        await unitOfWork.Accounts.CreateAccountAsync(item);

        var sendMail = new MailDto
        {
            ToEmail = request.Email,
            Subject = "Welcome to WonderLog",
            Body = $"Hello {request.FirstName},\n\nThank you for registering!\n\nBest regards,\nThe WonderLog Team"
        };
        await mailService.SendEmailAsync(sendMail);

        return true;
    }
}