using Microsoft.Extensions.Options;
using MongoDB.Driver;
using WonderLog.Domain;
using WonderLog.Infrastructure.Settings;

namespace WonderLog.Infrastructure
{
    public class DailyEntryRepository : RepositoryBase<DailyEntry>, IDailyEntryRepository
    {
        private readonly IMongoCollection<Trip> _tripCollection;
        private readonly IMongoCollection<Expenses> _expensesCollection;

        public DailyEntryRepository(IOptions<MongoDbSettings> settings) : base(settings)
        {
            _tripCollection = _database.GetCollection<Trip>("Trip");
            _expensesCollection = _database.GetCollection<Expenses>("Expenses");
        }

        public async Task CreateDailyEntryAsync(DailyEntry dailyEntry)
        {
            await CreateAsync(dailyEntry);
        }

        public async Task<List<DailyEntry>> GetAllDailyEntriesAsync()
        {
            return await GetAllAsync().ContinueWith(task => task.Result.ToList());
        }

        public async Task<List<DailyEntry>> GetDailyEntriesByTripId(Guid tripId)
        {
            var all = await GetAllAsync();
            return all.Where(d => d.TripId == tripId).ToList();
        }
        //public async Task<List<DailyEntry>> GetAllDailyEntriesByAccountIdAsync(Guid id)
        //{
        //    // Use Trip instead of List<Trip> in Builders<T>
        //    var filter = Builders<DailyEntry>.Filter.Eq("_id", id);

        //    return await _collection.Find(filter).ToListAsync();
        //}
        public async Task<List<DailyEntry>> GetAllDailyEntriesByAccountIdAsync(Guid accountId)
        {
            var trips = await _tripCollection.Find(x=>x.AccountId==accountId).ToListAsync();
            //var poId = trips.Where(x=>x.AccountId==accountId).ToList();

            if (!trips.Any())
                return new List<DailyEntry>();

            var tripIds = trips.Select(t => t.Id).ToList();
            var tripMap = trips.ToDictionary(t => t.Id); // za brzo lookup

            var filter = Builders<DailyEntry>.Filter.In(d => d.TripId, tripIds);
            var entries = await _collection.Find(filter).ToListAsync();

      
            foreach (var entry in entries)
            {
                if (tripMap.TryGetValue(entry.TripId, out var trip))
                    entry.Trip = trip;
            }

            return entries;
        }

        public async Task<DailyEntry> GetDailyEntryByIdAsync(Guid id)
        {
            return await _collection.Find(Builders<DailyEntry>.Filter.Eq("_id", id.ToString())).FirstOrDefaultAsync();
        }

        public async Task UpdateDailyEntryAsync(DailyEntry dailyEntry)
        {
            await UpdateAsync(
                dailyEntry.Id.ToString(),
                dailyEntry
            );
        }

        public async Task DeleteDailyEntryAsync(Guid id)
        {
            await DeleteAsync(id.ToString());
        }

        public async Task RecalculateTotalCostAsync(Guid dailyEntryId)
        {
            var expenses = await _database
                .GetCollection<Expenses>("Expenses")
                .Find(x => x.DailyEntryId == dailyEntryId)
                .ToListAsync();

            var totalCost = expenses
                .Sum(x => x.AmountInTripCurrency ?? 0);

            var dailyEntry = await GetDailyEntryByIdAsync(dailyEntryId);

            if (dailyEntry != null)
            {
                dailyEntry.TotalCost = totalCost;

                await UpdateDailyEntryAsync(dailyEntry);
            }
        }
    }
}