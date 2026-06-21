using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class UpdateAccountCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        
        public string? FirstName { get; set; }
        public string? LastName { get; set;  }  
        public string? Biography { get; set; }
        public string Email { get; set; } = null!;

    }

    public class UpdateAccountCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateAccountCommand, bool>
    {
        public async Task<bool> Handle(UpdateAccountCommand request, CancellationToken cancellationToken)
        {
            var getAcc =await  unitOfWork.Accounts.GetAccountByIdAsync(request.Id);
            getAcc.Email = request.Email;
            getAcc.FirstName = request.FirstName;
            getAcc.Biography = request.Biography;
            getAcc.LastName = request.LastName;
            
            await unitOfWork.Accounts.UpdateAccountAsync(getAcc);
            return true;
        }
    }
}
