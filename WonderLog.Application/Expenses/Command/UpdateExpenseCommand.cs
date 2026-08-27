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
            var trip = await unitOfWork.Trips
           .GetTripByIdAsync(request.TripId);

            var item = request.Adapt<Expenses>();

            if (trip?.Currency != null && request.Currency != null)
            {
                item.ExchangeRate = await unitOfWork.ExchangeRateCache
                    .GetOrFetchRateAsync(
                        request.Currency,
                        trip.Currency,
                        request.Date ?? DateTime.UtcNow);

                item.AmountInTripCurrency =
                    request.Amount * item.ExchangeRate;
            }

            await unitOfWork.Expenses.UpdateExpenseAsync(item);

            await unitOfWork.DailyEntries
                .RecalculateTotalCostAsync(request.DailyEntryId);

            return true;
        }

    }
}