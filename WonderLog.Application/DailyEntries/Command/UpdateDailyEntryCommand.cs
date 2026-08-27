using Mapster;
using MediatR;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class UpdateDailyEntryCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        public Guid TripId { get; set; }
        public string? Title { get; set; }
        public string? Text { get; set; }
        public string? Mood { get; set; }
        public string? Weather { get; set; }
      //  public decimal TotalCost { get; set; }
        public bool IsPublic { get; set; } = false;
        public DateTime? Date { get; set; }
        public List<string>? Tags { get; set; }
    }

    public class UpdateDailyEntryCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateDailyEntryCommand, bool>
    {
        public async Task<bool> Handle(UpdateDailyEntryCommand request, CancellationToken cancellationToken)
        {
            var item = request.Adapt<DailyEntry>();
            await unitOfWork.DailyEntries.UpdateDailyEntryAsync(item);
            return true;
        }
    }
}