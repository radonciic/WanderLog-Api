using MediatR;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class UpdateReportStatusCommand : IRequest<bool>
    {
        public required Guid Id { get; set; }
        public required string Status { get; set; }
    }

    public class UpdateReportStatusCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateReportStatusCommand, bool>
    {
        public async Task<bool> Handle(UpdateReportStatusCommand request, CancellationToken cancellationToken)
        {
            if (!Enum.TryParse<ReportStatus>(request.Status, ignoreCase: true, out var newStatus))
                return false;

            if (newStatus == ReportStatus.Removed)
            {
                var report = await unitOfWork.Reports.GetReportByIdAsync(request.Id);
                if (report is null)
                    return false;

                if (report.ContentType == ReportedContentType.Trip)
                    await unitOfWork.Trips.DeleteTripAsync(report.ContentId);
                else if (report.ContentType == ReportedContentType.Comment)
                    await unitOfWork.Comments.DeleteCommentAsync(report.ContentId);
            }

            await unitOfWork.Reports.UpdateReportStatusAsync(request.Id, newStatus);
            return true;
        }
    }
}