using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Domain
{
    public interface ICommentRepository
    {
        Task<Comment> GetCommentByIdAsync(Guid id);
        Task<List<Comment>> GetAllCommentsAsync();
        Task<List<Comment>> GetAllCommentsByTripIdAsync(Guid tripId);
        Task<List<Comment>> GetAllCommentsByTripIdsAsync(List<Guid> tripIds);
        Task<List<Comment>> GetAllCommentsByAccountIdAsync(Guid accountId);
        Task<List<Comment>> GetCommentsByIdsAsync(List<Guid> ids);
        Task<int> GetCommentCountByTripIdAsync(Guid tripId);
        Task CreateCommentAsync(Comment comment);
        Task UpdateCommentAsync(Comment comment);
        Task DeleteCommentAsync(Guid commentId);
    }
}
