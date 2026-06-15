using Mapster;
using MediatR;
using WonderLog.Application.Dto;
using WonderLog.Application.Services.Interfaces;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class CreateAccountCommand : IRequest<bool>
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Role { get; set; }
        public required string Email { get; set; }
        public required string PasswordHash { get; set; }
        public string? Avatar { get; set; }
        public string? Status { get; set; }
        public string? Biography { get; set; }
        public string? Phone { get; set; }
    }

    public class CreateAccountCommandHandler(IUnitOfWork unitOfWork,IMailService mailService) : IRequestHandler<CreateAccountCommand, bool>
    {
        public async Task<bool> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
        {
            var item = request.Adapt<Account>();
              await unitOfWork.Accounts.CreateAccountAsync(item);
          
           var sendMail = new MailDto { ToEmail = request.Email, Subject = "Welcome to WonderLog", Body = $"Hello {request.FirstName},\n\nThank you for creating an account with WonderLog. We are excited to have you on board!\n\nBest regards,\nThe WonderLog Team" };
            await mailService.SendEmailAsync(sendMail);
            return true;
        }
    }
}