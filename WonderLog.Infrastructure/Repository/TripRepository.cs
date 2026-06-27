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
    public class TripRepository : RepositoryBase<Trip>, ITripRepository
    {   
        public TripRepository(IOptions<MongoDbSettings> settings) : base(settings)
        {

        }

        public async Task<Trip> GetTripByIdAsync(Guid id)
        {
            return await _collection.Find(Builders<Trip>.Filter.Eq("_id", id.ToString())).FirstOrDefaultAsync();
        }

        public async Task<List<Trip>> GetAllTripsByAccountIdAsync(Guid id)
        {
            var filter = Builders<Trip>.Filter.Eq(t => t.AccountId, id);
            return await _collection.Find(filter).ToListAsync();
        }

        public async Task CreateTripAsync(Trip item)
        {
            await CreateAsync(item);
        }

        public async Task<List<Trip>> GetAllTripsAsync()
        {
            var filter = Builders<Trip>.Filter.Eq("IsPublic", true);

            return await _collection.Find(filter).ToListAsync();
        }

        public async Task UpdateTripAsync(Trip item)
        {
           await UpdateAsync(item.Id.ToString(), item);
        }

        public async Task DeleteTripAsync(Guid id)
        {
            await DeleteAsync(id.ToString());
        }

        public async Task<List<Trip>> GetTripsByIdsAsync(List<Guid> ids)
        {
            var filter = Builders<Trip>.Filter.In(t => t.Id, ids);
            return await _collection.Find(filter).ToListAsync();
        }
    }
}
