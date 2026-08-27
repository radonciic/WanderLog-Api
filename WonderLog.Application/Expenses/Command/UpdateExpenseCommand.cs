// UpdateExpenseCommand.cs
using Mapster;
using MediatR;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class UpdateExpenseCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        public Guid TripId { get; set; }
        public Guid DailyEntryId { get; set; }
        public Guid DestinationId { get; set; }
        public decimal? Amount { get; set; }
        public string? Description { get; set; }
        public DateTime? Date { get; set; }
        public string? Currency { get; set; }
        public string? Category { get; set; }
    }

    public class UpdateExpenseCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateExpenseCommand, bool>
    {
        public async Task<bool> Handle(UpdateExpenseCommand request, CancellationToken cancellationToken)
        {
            var item = request.Adapt<Expenses>();
            await unitOfWork.Expenses.UpdateExpenseAsync(item);
            return true;
        }
    }
}