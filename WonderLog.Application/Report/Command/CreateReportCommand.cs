using MediatR;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class CreateReportCommand : IRequest<bool>
    {
        public required ReportedContentType ContentType { get; set; }
        public required Guid ContentId { get; set; }
        public required Guid ReportedByAccountId { get; set; }
        public string? Reason { get; set; }
    }

    public class CreateReportCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateReportCommand, bool>
    {
        public async Task<bool> Handle(CreateReportCommand request, CancellationToken cancellationToken)
        {
            var report = new Report
            {
                ContentType = request.ContentType,
                ContentId = request.ContentId,
                ReportedByAccountId = request.ReportedByAccountId,
                Reason = request.Reason,
                Status = ReportStatus.Pending
            };

            await unitOfWork.Reports.CreateReportAsync(report);
            return true;
        }
    }
}