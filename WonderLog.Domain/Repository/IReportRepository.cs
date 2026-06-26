using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Domain
{
    public interface IReportRepository
    {
        Task<List<Report>> GetAllReportsAsync();
        Task<Report?> GetReportByIdAsync(Guid id);
        Task CreateReportAsync(Report report);
        Task UpdateReportStatusAsync(Guid id, ReportStatus status);
    }
}