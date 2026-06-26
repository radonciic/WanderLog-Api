using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediatR;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class UpdateReportStatusCommand : IRequest<bool>
    {
        public required Guid ReportId { get; set; }
        public required ReportStatus NewStatus { get; set; }
    }

    public class UpdateReportStatusCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateReportStatusCommand, bool>
    {
        public async Task<bool> Handle(UpdateReportStatusCommand request, CancellationToken cancellationToken)
        {
            if (request.NewStatus == ReportStatus.Removed)
            {
                var report = await unitOfWork.Reports.GetReportByIdAsync(request.ReportId);
                if (report is null)
                    return false;

                if (report.ContentType == ReportedContentType.Trip)
                    await unitOfWork.Trips.DeleteTripAsync(report.ContentId);
                else if (report.ContentType == ReportedContentType.Comment)
                    await unitOfWork.Comments.DeleteCommentAsync(report.ContentId);
            }

            await unitOfWork.Reports.UpdateReportStatusAsync(request.ReportId, request.NewStatus);
            return true;
        }
    }
}