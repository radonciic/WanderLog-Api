using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace WonderLog.Domain
{
    public interface ITripRepository
    {
        Task<Trip> GetTripByIdAsync(Guid id);
        Task<List<Trip>> GetAllTripsAsync();
        Task<List<Trip>> GetTripsByIdsAsync(List<Guid> ids);
        Task<List<Trip>> GetAllTripsByAccountIdAsync(Guid id);
        Task CreateTripAsync(Trip trip);
        Task UpdateTripAsync(Trip trip);
        Task DeleteTripAsync(Guid tripId);
    }
}
