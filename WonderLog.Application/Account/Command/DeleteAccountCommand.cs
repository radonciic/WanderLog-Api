using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class DeleteAccountCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
    }

    public class DeleteAccountCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteAccountCommand, bool>
    {
        public async Task<bool> Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
        {
            await unitOfWork.Accounts.DeleteAccountAsync(request.Id);
            return true;
        }
    }
}
