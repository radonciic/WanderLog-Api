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
            await unitOfWork.Expenses.DeleteExpenseAsync(request.Id);
            return true;
        }
    }
}