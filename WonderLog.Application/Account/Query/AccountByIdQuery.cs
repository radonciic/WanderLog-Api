using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Application.Dto;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class AccountByIdQuery : IRequest<AccountDto>
    {
        public Guid Id { get; set; }
    }

    public class AccountByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<AccountByIdQuery, AccountDto>
    {
        public async Task<AccountDto> Handle(AccountByIdQuery request, CancellationToken cancellationToken)
        {
            var res= await unitOfWork.Accounts.GetAccountByIdAsync(request.Id);
            return res.Adapt<AccountDto>();
        }
    }
}
