using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mapster;
using MediatR;
using WonderLog.Application.Dto;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class GetPendingReportsQuery : IRequest<List<ReportDto>>
    {
    }

    public class GetPendingReportsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetPendingReportsQuery, List<ReportDto>>
    {
        public async Task<List<ReportDto>> Handle(GetPendingReportsQuery request, CancellationToken cancellationToken)
        {
            var allReports = await unitOfWork.Reports.GetAllReportsAsync();
            var pendingReports = allReports.Where(r => r.Status == ReportStatus.Pending).ToList();

            if (!pendingReports.Any())
                return new List<ReportDto>();

            var reporterIds = pendingReports.Select(r => r.ReportedByAccountId).Distinct().ToList();
            var accounts = await unitOfWork.Accounts.GetAccountsByIdsAsync(reporterIds);
            var accountsById = accounts.ToDictionary(a => a.Id);

            var tripIds = pendingReports.Where(r => r.ContentType == ReportedContentType.Trip)
                .Select(r => r.ContentId).Distinct().ToList();
            var commentIds = pendingReports.Where(r => r.ContentType == ReportedContentType.Comment)
                .Select(r => r.ContentId).Distinct().ToList();

            var trips = tripIds.Any()
                ? await unitOfWork.Trips.GetTripsByIdsAsync(tripIds)
                : new List<Trip>();
            var comments = commentIds.Any()
                ? await unitOfWork.Comments.GetCommentsByIdsAsync(commentIds)
                : new List<Comment>();

            var tripsById = trips.ToDictionary(t => t.Id);
            var commentsById = comments.ToDictionary(c => c.Id);

            var result = new List<ReportDto>();

            foreach (var report in pendingReports)
            {
                string? title = report.ContentType switch
                {
                    ReportedContentType.Trip => tripsById.TryGetValue(report.ContentId, out var trip) ? trip.Title : null,
                    ReportedContentType.Comment => commentsById.TryGetValue(report.ContentId, out var comment) ? comment.CommentText : null,
                    _ => null
                };

                accountsById.TryGetValue(report.ReportedByAccountId, out var reporter);

                result.Add(new ReportDto
                {
                    Id = report.Id,
                    ContentType = report.ContentType.Adapt<ReportedContentTypeDto>(),
                    ContentId = report.ContentId,
                    ContentTitle = title,
                    ReportedByAccountId = report.ReportedByAccountId,
                    ReportedByName = reporter != null ? $"{ reporter.FirstName} {reporter.LastName}" : null,
                    Reason = report.Reason,
                    Status = report.Status.Adapt<ReportStatusDto>(),
                });
            }

            return result;
        }
    }
}