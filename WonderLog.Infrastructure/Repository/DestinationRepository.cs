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
        public DestinationRepository(IOptions<MongoDbSettings> settings) : base(settings)
        {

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
    }
}
