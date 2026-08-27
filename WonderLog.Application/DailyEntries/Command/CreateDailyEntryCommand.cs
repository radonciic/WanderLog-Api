using Mapster;
using MediatR;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class CreateDailyEntryCommand : IRequest<bool>
    {
        public Guid TripId { get; set; }
        public string? Title { get; set; }
        public string? Text { get; set; }
        public string? Mood { get; set; }
        public string? Weather { get; set; }
       // public decimal TotalCost { get; set; }
        public bool IsPublic { get; set; } = false;
        public DateTime? Date { get; set; }
        public List<string>? Tags { get; set; }z
    }
        public class CreateDailyEntryCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateDailyEntryCommand, bool>
        {
            public async Task<bool> Handle(CreateDailyEntryCommand request, CancellationToken cancellationToken)
            {
                var item = request.Adapt<DailyEntry>();
                await unitOfWork.DailyEntries.CreateDailyEntryAsync(item);
                return true;
            }
        }
   
}