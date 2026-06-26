using Microsoft.Extensions.Options;
using MongoDB.Driver;
using WonderLog.Domain;
using WonderLog.Infrastructure.Settings;

namespace WonderLog.Infrastructure
{
    public class LikeRepository : RepositoryBase<Like>, ILikeRepository
    {
        public LikeRepository(IOptions<MongoDbSettings> settings) : base(settings)
        {

        }

        public async Task<Like> GetLikeByIdAsync(Guid id)
        {
            return await _collection.Find(Builders<Like>.Filter.Eq("_id", id.ToString())).FirstOrDefaultAsync();
        }

        public async Task<List<Like>> GetAllLikesAsync()
        {
            return await _collection.Find(Builders<Like>.Filter.Empty).ToListAsync();
        }

        public async Task<List<Like>> GetAllLikesByAccountIdAsync(Guid accountId)
        {
            var filter = Builders<Like>.Filter.Eq(l => l.AccountId, accountId);
            return await _collection.Find(filter).ToListAsync();
        }

        public async Task<List<Like>> GetAllLikesByTripIdAsync(Guid tripId)
        {
            var filter = Builders<Like>.Filter.Eq(l => l.TripId, tripId);
            return await _collection.Find(filter).ToListAsync();
        }

        public async Task<Like> GetLikeByAccountAndTripAsync(Guid accountId, Guid tripId)
        {
            var filter = Builders<Like>.Filter.And(
                Builders<Like>.Filter.Eq(l => l.AccountId, accountId),
                Builders<Like>.Filter.Eq(l => l.TripId, tripId));
            return await _collection.Find(filter).FirstOrDefaultAsync();
        }

        public Task<int> GetLikeCountByTripIdAsync(Guid tripId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> HasAccountLikedTripAsync(Guid accountId, Guid tripId)
        {
            throw new NotImplementedException();
        }

        public async Task CreateLikeAsync(Like like)
        {
            await CreateAsync(like);
        }

        public async Task DeleteLikeAsync(Guid likeId)
        {
            await DeleteAsync(likeId.ToString());
        }

      
        public async Task<List<Like>> GetAllLikesByTripIdsAsync(List<Guid> tripIds)
        {
            var filter = Builders<Like>.Filter.In(l => l.TripId, tripIds);
            return await _collection.Find(filter).ToListAsync();
        }

    }
}
