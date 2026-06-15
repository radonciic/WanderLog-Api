using Mapster;
using MediatR;
using WonderLog.Application.Dto;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class DailyEntriesByTripIdQuery : IRequest<List<DailyEntryDto>>
    {
        public Guid TripId { get; set; }
    }

    public class DailyEntriesByTripIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<DailyEntriesByTripIdQuery, List<DailyEntryDto>>
    {
        public async Task<List<DailyEntryDto>> Handle(DailyEntriesByTripIdQuery request, CancellationToken cancellationToken)
        {
            var entries = await unitOfWork.DailyEntries.GetDailyEntriesByTripId(request.TripId);
            return entries.Adapt<List<DailyEntryDto>>();
        }
    }
}