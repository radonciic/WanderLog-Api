using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;


namespace WonderLog.Application
{
    public class ReportDto
    {
        public Guid Id { get; set; }
        public ReportedContentTypeDto ContentType { get; set; }
        public Guid ContentId { get; set; }
        public string? ContentTitle { get; set; }
        public Guid ReportedByAccountId { get; set; }
        public string? ReportedByName { get; set; }
        public string? Reason { get; set; }
        public ReportStatusDto Status { get; set; }
    }
}