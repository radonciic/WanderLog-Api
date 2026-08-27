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
            var trip = await unitOfWork.Trips
           .GetTripByIdAsync(request.TripId);

            var item = request.Adapt<Expenses>();
            item.Id = Guid.NewGuid();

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

            await unitOfWork.Expenses.CreateExpenseAsync(item);

            await unitOfWork.DailyEntries.RecalculateTotalCostAsync(request.DailyEntryId);

            return true;
        }

       
    }

}