using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Application.Dto;

using WonderLog.Application.Services.Interfaces;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class LoginQuery : IRequest<AuthenticationDto>
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class LoginQueryHandler(IUnitOfWork unitOfWork, ITokenService tokenService) : IRequestHandler<LoginQuery, AuthenticationDto>
    {
        public async Task<AuthenticationDto> Handle(LoginQuery request, CancellationToken cancellationToken)
        {
            var acc= await unitOfWork.Accounts.Login(request.Email,request.Password);
            if(acc==null)
            {
                return await Task.FromResult(new AuthenticationDto
                {
                    IsSuccessful = false,
                    ErrorMessage = "Invalid email or password."
                });
            }
            var response = new AuthenticationDto
            {
                AccessToken = tokenService.GenerateToken(acc.Adapt<AccountDto>()),
                AccountId = acc.Id.ToString(),
                
                IsSuccessful = true,
                UserInfo = acc.FirstName + " " + acc.LastName,
            };

            return response;
        }
    }
}
