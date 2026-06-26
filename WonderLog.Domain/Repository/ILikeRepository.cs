using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Domain
{
    public interface ILikeRepository
    {
        Task<Like> GetLikeByIdAsync(Guid id);
        Task<List<Like>> GetAllLikesAsync();
        Task<List<Like>> GetAllLikesByTripIdAsync(Guid tripId);
        Task<List<Like>> GetAllLikesByTripIdsAsync(List<Guid> tripIds);
        Task<List<Like>> GetAllLikesByAccountIdAsync(Guid accountId);
        Task<Like?> GetLikeByAccountAndTripAsync(Guid accountId, Guid tripId);
        Task<bool> HasAccountLikedTripAsync(Guid accountId, Guid tripId);
        Task<int> GetLikeCountByTripIdAsync(Guid tripId);
        Task CreateLikeAsync(Like like);
        Task DeleteLikeAsync(Guid likeId);
    }
}
