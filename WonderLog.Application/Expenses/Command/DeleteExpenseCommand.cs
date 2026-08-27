using MediatR;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class DeleteExpenseCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
    }

    public class DeleteExpenseCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteExpenseCommand, bool>
    {
        public async Task<bool> Handle(DeleteExpenseCommand request, CancellationToken cancellationToken)
        {
            var expense = await unitOfWork.Expenses
            .GetExpenseByIdAsync(request.Id);

            if (expense == null)
                return false;

            await unitOfWork.Expenses
                .DeleteExpenseAsync(request.Id);

            if (expense.DailyEntryId.HasValue)
            {
                await unitOfWork.DailyEntries
                    .RecalculateTotalCostAsync(expense.DailyEntryId.Value);
            }

            return true;
        }
    }
}