using MediatR;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class ExpensesByAccountIdQuery : IRequest<List<Expenses>>
    {
        public Guid Id { get; set; }
    }

    public class ExpensesByAccountIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<ExpensesByAccountIdQuery, List<Expenses>>
    {
        public Task<List<Expenses>> Handle(ExpensesByAccountIdQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.Expenses.GetExpensesByAccountId(request.Id);
        }
    }
}