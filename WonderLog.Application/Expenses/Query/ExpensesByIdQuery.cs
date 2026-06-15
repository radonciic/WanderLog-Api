using MediatR;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class ExpenseByIdQuery : IRequest<Expenses>
    {
        public Guid Id { get; set; }
    }

    public class ExpenseByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<ExpenseByIdQuery, Expenses>
    {
        public Task<Expenses> Handle(ExpenseByIdQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.Expenses.GetExpenseByIdAsync(request.Id);
        }
    }
}