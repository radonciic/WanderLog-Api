using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.Options;
using MongoDB.Driver;
using WonderLog.Domain;
using WonderLog.Infrastructure.Settings;

namespace WonderLog.Infrastructure
{
    public class ReportRepository : RepositoryBase<Report>, IReportRepository
    {
        public ReportRepository(IOptions<MongoDbSettings> settings) : base(settings)
        {
        }

        public async Task<List<Report>> GetAllReportsAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        public async Task<Report?> GetReportByIdAsync(Guid id)
        {
            return await _collection.Find(Builders<Report>.Filter.Eq("_id", id.ToString())).FirstOrDefaultAsync();
        }

        public async Task CreateReportAsync(Report report)
        {
            await CreateAsync(report);
        }

        public async Task UpdateReportStatusAsync(Guid id, ReportStatus status)
        {
            var filter = Builders<Report>.Filter.Eq("_id", id.ToString());
            var update = Builders<Report>.Update.Set(r => r.Status, status);
            await _collection.UpdateOneAsync(filter, update);
        }
    }
}
