// ExpensesByTripIdQuery.cs
using MediatR;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class ExpensesByTripIdQuery : IRequest<List<Expenses>>
    {
        public Guid TripId { get; set; }
    }

    public class ExpensesByTripIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<ExpensesByTripIdQuery, List<Expenses>>
    {
        public Task<List<Expenses>> Handle(ExpensesByTripIdQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.Expenses.GetExpensesByTripIdAsync(request.TripId);
        }
    }
}