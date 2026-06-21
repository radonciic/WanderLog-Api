using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;
using WonderLog.Infrastructure.Settings;

namespace WonderLog.Infrastructure
{
    public class ItineraryItemsRepository : RepositoryBase<ItineraryItems>, IItineraryItemsRepository
    {

        private readonly IMongoCollection<Destination> _destinationCollection;

        public ItineraryItemsRepository(IOptions<MongoDbSettings> settings)
            : base(settings)
        {
            _destinationCollection = _database.GetCollection<Destination>("Destination");
        }

        public async Task CreateItineraryAsync(ItineraryItems itineraryItems)
        {
            await CreateAsync(itineraryItems);
        }

        public async Task<List<ItineraryItems>> GetAllItineraryItemsAsync()
        {
            return await GetAllAsync()
                .ContinueWith(task => task.Result.ToList());
        }

        public async Task<List<ItineraryItems>> GetItineraryByDestinationId(Guid destinationId)
        {
            var all = await GetAllAsync();

            return all
                .Where(d => d.DestinationId == destinationId)
                .ToList();
        }

        public async Task UpdateItineraryAsync(ItineraryItems itineraryItems)
        {
            await UpdateAsync(
                itineraryItems.Id.ToString(),
                itineraryItems
            );
        }

        public async Task DeleteItineraryAsync(Guid id)
        {
            await DeleteAsync(id.ToString());
        }

        public async Task<List<ItineraryItems>> GetItineraryByTripId(Guid tripId)
        {
            var destinations = await _destinationCollection
                .Find(d => d.TripId == tripId)
                .ToListAsync();

            if (!destinations.Any())
                return new List<ItineraryItems>();

            var destinationIds = destinations.Select(d => d.Id).ToList();

            // Filtriraj direktno u Mongo, ne u memoriji
            var items = await _collection
                .Find(i => i.DestinationId.HasValue && destinationIds.Contains(i.DestinationId.Value))
                .ToListAsync();

            var destinationMap = destinations.ToDictionary(d => d.Id);
            foreach (var item in items)
                item.Destination = destinationMap[item.DestinationId!.Value];

            return items;
        }

        public async Task<ItineraryItems> GetItineraryItemsByIdAsync(Guid Id)
        {
            return await _collection.Find(Builders<ItineraryItems>.Filter.Eq("_id", Id.ToString())).FirstOrDefaultAsync();

        }
        public async Task<List<ItineraryItems>> GetItineraryItemsByDestinationIdsAsync(List<Guid> destinationIds)
        {
            var idsAsString = destinationIds.Select(id => id.ToString()).ToList();
            var filter = Builders<ItineraryItems>.Filter.In("DestinationId", idsAsString);
            return await _collection.Find(filter).ToListAsync();
        }
    }
}