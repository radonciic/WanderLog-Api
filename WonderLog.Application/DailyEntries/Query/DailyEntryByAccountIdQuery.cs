using MediatR;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class DailyEntriesByAccountIdQuery : IRequest<List<DailyEntry>>
    {
        public Guid Id { get; set; }
    }

    public class DailyEntriesByAccountIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<DailyEntriesByAccountIdQuery, List<DailyEntry>>
    {
        public Task<List<DailyEntry>> Handle(DailyEntriesByAccountIdQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.DailyEntries.GetAllDailyEntriesByAccountIdAsync(request.Id);
        }
    }
}