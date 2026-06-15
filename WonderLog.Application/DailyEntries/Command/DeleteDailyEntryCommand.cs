using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class DeleteDailyEntryCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
    }

    public class DeleteDailyEntryCommandHandler(IUnitOfWork unitOfWork)
        : IRequestHandler<DeleteDailyEntryCommand, bool>
    {
        public async Task<bool> Handle(
            DeleteDailyEntryCommand request,
            CancellationToken cancellationToken)
        {
            await unitOfWork.DailyEntries.DeleteDailyEntryAsync(request.Id);

            return true;
        }
    }
}
