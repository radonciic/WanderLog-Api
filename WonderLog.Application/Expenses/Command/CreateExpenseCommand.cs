using Mapster;
using MediatR;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class CreateExpenseCommand : IRequest<bool>
    {
        public Guid TripId { get; set; }
        public Guid DailyEntryId { get; set; }
        public Guid DestinationId { get; set; }
        public decimal? Amount { get; set; }
        public string? Description { get; set; }
        public DateTime? Date { get; set; }
        public string? Currency { get; set; }
        public string? Category { get; set;}
    }

    public class CreateExpenseCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateExpenseCommand, bool>
    {
        public async Task<bool> Handle(CreateExpenseCommand request, CancellationToken cancellationToken)
        {
            var item = request.Adapt<Expenses>();
            item.Id = Guid.NewGuid();
            await unitOfWork.Expenses.CreateExpenseAsync(item);
            return true;
        }
    }
}