using Mapster;
using MediatR;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class CreateReportCommand : IRequest<bool>
    {
        public ReportedContentType ContentType { get; set; }
        public Guid ContentId { get; set; }
        public Guid ReportedByAccountId { get; set; }
        public string? Reason { get; set; }
    }

    public class CreateReportCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<CreateReportCommand, bool>
    {
        public async Task<bool> Handle(
            CreateReportCommand request,
            CancellationToken cancellationToken)
        {
            if (request.ContentType == ReportedContentType.Comment)
            {
                var comment = await unitOfWork.Comments
                    .GetCommentByIdAsync(request.ContentId);

                if (comment == null)
                    throw new Exception("Komentar ne postoji.");

                if (comment.AccountId == request.ReportedByAccountId)
                    throw new UnauthorizedAccessException(
                        "Ne možete prijaviti sopstveni komentar.");
            }

            if (request.ContentType == ReportedContentType.Trip)
            {
                var trip = await unitOfWork.Trips
                    .GetTripByIdAsync(request.ContentId);

                if (trip == null)
                    throw new Exception("Objava ne postoji.");

                if (trip.AccountId == request.ReportedByAccountId)
                    throw new UnauthorizedAccessException(
                        "Ne možete prijaviti sopstvenu objavu.");
            }



            var item = request.Adapt<Report>();
            await unitOfWork.Reports.CreateReportAsync(item);

            return true;
        }
    }
}