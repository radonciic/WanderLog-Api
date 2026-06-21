using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;
using WonderLog.Domain;
using WonderLog.Infrastructure;
using WonderLog.Infrastructure.Settings;


namespace WonderLog.Infrastructure
{
    public class DestinationRepository : RepositoryBase<Destination>, IDestinationRepository
    {
        private readonly IMongoCollection<Trip> _tripCollection;

        public DestinationRepository(IOptions<MongoDbSettings> settings) : base(settings)
        {
            _tripCollection = _database.GetCollection<Trip>("Trip");
        }
        private static readonly List<Destination> _items = [];

        public async Task CreateDestinationAsync(Destination destination)
        {
            await CreateAsync(destination);
        }

        public async Task<List<Destination>> GetAllDestinationsAsync()
        {
            return await GetAllAsync().ContinueWith(task => task.Result.ToList());
        }

        public async Task<List<Destination>> GetDestinationsByTripId(Guid tripId)
        {
            var all = await GetAllAsync();
            return all.Where(d => d.TripId == tripId).ToList();
        }

        public async Task<Destination> GetDestinationByIdAsync(Guid id)
        {
            return await _collection.Find(Builders<Destination>.Filter.Eq("_id", id.ToString())).FirstOrDefaultAsync();

        }
        public async Task UpdateDestinationAsync(Destination destination)
        {
            await UpdateAsync(
                destination.Id.ToString(),
                destination
            );
        }

        public async Task DeleteDestinationAsync(string id)
        {
            await DeleteAsync(id);
        }
        public async Task<List<Destination>> GetDestinationsByTripIdsAsync(List<Guid> tripIds)
        {
            var idsAsString = tripIds.Select(id => id.ToString()).ToList();
            var filter = Builders<Destination>.Filter.In("TripId", idsAsString);
            return await _collection.Find(filter).ToListAsync();
        }
        public async Task<List<Destination>> GetAllDestinationsByAccountIdAsync(Guid accountId)
        {
            var trips = await _tripCollection.Find(x => x.AccountId == accountId).ToListAsync();
            //var poId = trips.Where(x=>x.AccountId==accountId).ToList();

            if (!trips.Any())
                return new List<Destination>();

            var tripIds = trips.Select(t => t.Id).ToList();
            var tripMap = trips.ToDictionary(t => t.Id); // za brzo lookup

            var filter = Builders<Destination>.Filter.In(d => d.TripId, tripIds);
            var destinations = await _collection.Find(filter).ToListAsync();

            // Ručno popuni Trip navigation property
            foreach (var destination in destinations)
            {
                if (tripMap.TryGetValue(destination.TripId, out var trip))
                    destination.Trip = trip;
            }

            return destinations;
        }
    }
}
