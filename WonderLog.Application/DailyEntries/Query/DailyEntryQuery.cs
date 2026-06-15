using MediatR;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class DailyEntryQuery : IRequest<List<DailyEntry>>
    {
    }

    public class DailyEntryQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<DailyEntryQuery, List<DailyEntry>>
    {
        public Task<List<DailyEntry>> Handle(DailyEntryQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.DailyEntries.GetAllDailyEntriesAsync();
        }
    }
}