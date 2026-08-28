using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Domain
{
    public interface IDailyEntryRepository
    {
        Task<List<DailyEntry>> GetAllDailyEntriesAsync();
        Task<List<DailyEntry>> GetDailyEntriesByTripId(Guid tripId);
        Task<List<DailyEntry>> GetAllDailyEntriesByAccountIdAsync(Guid id);
        Task<DailyEntry> GetDailyEntryByIdAsync(Guid id);
        Task<List<DailyEntry>> GetDailyEntriesByTripIdsAsync(List<Guid> tripIds);
        Task CreateDailyEntryAsync(DailyEntry dailyEntry);
        Task UpdateDailyEntryAsync(DailyEntry dailyEntry);
        Task DeleteDailyEntryAsync(Guid id);
    }
}
