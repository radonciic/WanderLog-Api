using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    public class CommentRepository : RepositoryBase<Comment>, ICommentRepository
    {
        public CommentRepository(IOptions<MongoDbSettings> settings) : base(settings)
        {
        }
        public async Task<Comment> GetCommentByIdAsync(Guid id)
        {
            return await _collection.Find(Builders<Comment>.Filter.Eq("_id", id.ToString())).FirstOrDefaultAsync();
        }
        public async Task<List<Comment>> GetAllCommentsAsync()
        {
            return await _collection.Find(Builders<Comment>.Filter.Empty).ToListAsync();
        }
        public async Task<List<Comment>> GetAllCommentsByTripIdAsync(Guid tripId)
        {
            var filter = Builders<Comment>.Filter.Eq(c => c.TripId, tripId);
            return await _collection.Find(filter).ToListAsync();
        }
        public async Task<List<Comment>> GetAllCommentsByTripIdsAsync(List<Guid> tripIds)
        {
            var filter = Builders<Comment>.Filter.In(c => c.TripId, tripIds);
            return await _collection.Find(filter).ToListAsync();
        }
        public async Task<List<Comment>> GetAllCommentsByAccountIdAsync(Guid accountId)
        {
            var filter = Builders<Comment>.Filter.Eq(c => c.AccountId, accountId);
            return await _collection.Find(filter).ToListAsync();
        }
        public async Task<int> GetCommentCountByTripIdAsync(Guid tripId)
        {
            var filter = Builders<Comment>.Filter.Eq(c => c.TripId, tripId);
            return (int)await _collection.CountDocumentsAsync(filter);
        }
        public async Task CreateCommentAsync(Comment comment)
        {
            await CreateAsync(comment);
        }
        public async Task UpdateCommentAsync(Comment comment)
        {
            await UpdateAsync(comment.Id.ToString(), comment);
        }
        public async Task DeleteCommentAsync(Guid commentId)
        {
            await DeleteAsync(commentId.ToString());
        }

        public async Task<List<Comment>> GetCommentsByIdsAsync(List<Guid> ids)
        {
            var filter = Builders<Comment>.Filter.In(c => c.Id, ids);
            return await _collection.Find(filter).ToListAsync();
        }
    }
}