using Microsoft.Extensions.Options;
using MongoDB.Driver;
using WonderLog.Domain;
using WonderLog.Infrastructure.Settings;

namespace WonderLog.Infrastructure
{
    public class ExpensesRepository : RepositoryBase<Expenses>, IExpensesRepository
    {
        private readonly IMongoCollection<Trip> _tripCollection;

        public ExpensesRepository(IOptions<MongoDbSettings> settings) : base(settings)
        {
            _tripCollection = _database.GetCollection<Trip>("Trip");
        }

        public async Task<Expenses> GetExpenseByIdAsync(Guid id)
        {
            return await _collection.Find(Builders<Expenses>.Filter.Eq("_id", id.ToString())).FirstOrDefaultAsync();
        }

        public async Task<List<Expenses>> GetExpensesByTripIdAsync(Guid tripId)
        {
            var filter = Builders<Expenses>.Filter.Eq("TripId", tripId.ToString());
            return await _collection.Find(filter).ToListAsync();
        }

        public async Task<List<Expenses>> GetExpensesByDailyEntryIdAsync(Guid dailyEntryId)
        {
            var filter = Builders<Expenses>.Filter.Eq("DailyEntryId", dailyEntryId.ToString());
            return await _collection.Find(filter).ToListAsync();
        }

        public async Task<List<Expenses>> GetExpensesByDestinationIdAsync(Guid destinationId)
        {
            var filter = Builders<Expenses>.Filter.Eq("DestinationId", destinationId.ToString());
            return await _collection.Find(filter).ToListAsync();
        }

        public async Task CreateExpenseAsync(Expenses expense)
        {
            await CreateAsync(expense);
        }

        public async Task UpdateExpenseAsync(Expenses expense)
        {
            await UpdateAsync(expense.Id.ToString(), expense);
        }

        public async Task DeleteExpenseAsync(Guid id)
        {
            await DeleteAsync(id.ToString());
        }

        public async Task<List<Expenses>> GetExpensesByAccountId(Guid accountId)
        {
            var trips = await _tripCollection.Find(x => x.AccountId == accountId).ToListAsync();
            //var poId = trips.Where(x=>x.AccountId==accountId).ToList();

            if (!trips.Any())
                return new List<Expenses>();

            var tripIds = trips.Select(t => t.Id).ToList();
            var tripMap = trips.ToDictionary(t => t.Id); // za brzo lookup

            var filter = Builders<Expenses>.Filter.In(d => d.TripId, tripIds);
            var expenses = await _collection.Find(filter).ToListAsync();

            // Ručno popuni Trip navigation property
            foreach (var entry in expenses)
            {
                if (tripMap.TryGetValue(entry.TripId, out var trip))
                    entry.Trip = trip;
            }

            return expenses;
        }
    }
}