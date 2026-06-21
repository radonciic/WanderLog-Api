using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Domain
{
    public interface IItineraryItemsRepository
    {
        Task<ItineraryItems> GetItineraryItemsByIdAsync(Guid Id);
        Task<List<ItineraryItems>> GetAllItineraryItemsAsync();
        Task<List<ItineraryItems>> GetItineraryByDestinationId(Guid destinationId);
        Task<List<ItineraryItems>> GetItineraryItemsByDestinationIdsAsync(List<Guid> destinationIds);

        Task<List<ItineraryItems>> GetItineraryByTripId(Guid tripId);
        Task CreateItineraryAsync(ItineraryItems itineraryItems);
        Task UpdateItineraryAsync(ItineraryItems itineraryItems);
        Task DeleteItineraryAsync(Guid id);
    }
}