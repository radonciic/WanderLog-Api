using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class RemoveDailyEntryPhotoCommand : IRequest<bool>
    {
        public Guid DailyEntryId { get; set; }
        public string FileName { get; set; } = string.Empty;
    }

    public class RemoveDailyEntryPhotoCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<RemoveDailyEntryPhotoCommand, bool>
    {
        public async Task<bool> Handle(RemoveDailyEntryPhotoCommand request, CancellationToken cancellationToken)
        {
            var entry = await unitOfWork.DailyEntries.GetDailyEntryByIdAsync(request.DailyEntryId);
            if (entry?.Photos is null)
                return false;

            var photoToRemove = entry.Photos.FirstOrDefault(p => p.Url.EndsWith(request.FileName));
            if (photoToRemove is null)
                return false;

            entry.Photos.Remove(photoToRemove);
            await unitOfWork.DailyEntries.UpdateDailyEntryAsync(entry);
            return true;
        }
    }
}