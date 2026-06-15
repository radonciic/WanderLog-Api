using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class AccountQuery : IRequest<List<Account>>
    {
    }

    public class AccountQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<AccountQuery, List<Account>>
    {
        public Task<List<Account>> Handle(AccountQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.Accounts.GetAllAccountsAsync();
        }
    }
}
