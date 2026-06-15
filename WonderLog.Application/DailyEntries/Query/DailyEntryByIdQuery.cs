using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class DailyEntryByIdQuery : IRequest<DailyEntry>
    {
        public Guid Id { get; set; }
    }
    public class DailyEntryByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<DailyEntryByIdQuery, DailyEntry>
    {
        public Task<DailyEntry> Handle(DailyEntryByIdQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.DailyEntries.GetDailyEntryByIdAsync(request.Id);
        }
    }
}
