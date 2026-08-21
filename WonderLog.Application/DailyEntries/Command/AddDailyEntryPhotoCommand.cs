using MediatR;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class AddDailyEntryPhotoCommand : IRequest<bool>
    {
        public Guid DailyEntryId { get; set; }
        public DailyEntryPhoto Photo { get; set; } = null!;
    }

    public class AddDailyEntryPhotoCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<AddDailyEntryPhotoCommand, bool>
    {
        public async Task<bool> Handle(AddDailyEntryPhotoCommand request, CancellationToken cancellationToken)
        {
            var entry = await unitOfWork.DailyEntries.GetDailyEntryByIdAsync(request.DailyEntryId);
            if (entry is null)
                return false;

            entry.Photos ??= new List<DailyEntryPhoto>();
            entry.Photos.Add(request.Photo);

            await unitOfWork.DailyEntries.UpdateDailyEntryAsync(entry);
            return true;
        }
    }
}