using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class ReportCreateOrUpdateDto
    {
        public Guid Id { get; set; }
        public ReportedContentTypeDto? ContentType { get; set; }
        public Guid? ContentId { get; set; }
        public Guid? ReportedByAccountId { get; set; }
        public string? Reason { get; set; }
        public ReportStatusDto? Status { get; set; }
    }
    public class ReportUpdateStatusDto
    {
        public Guid Id { get; set; }
        public string? Status { get; set; }
    }
}