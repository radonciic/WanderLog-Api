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
        public string? Avatar { get; set; }
        public string? First { get; set; }
        public string? LastName { get; set;  }  
        public string? Biography { get; set; }
   
    }

    public class UpdateAccountCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateAccountCommand, bool>
    {
        public async Task<bool> Handle(UpdateAccountCommand request, CancellationToken cancellationToken)
        {
            var item = request.Adapt<Account>();
            await unitOfWork.Accounts.UpdateAccountAsync(item);
            return true;
        }
    }
}
