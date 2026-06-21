using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;


namespace WonderLog.Domain
{
    public interface IDestinationRepository
    {
        Task<List<Destination>> GetAllDestinationsAsync();
        Task<List<Destination>> GetAllDestinationsByAccountIdAsync(Guid accountId);
        Task<List<Destination>> GetDestinationsByTripIdsAsync(List<Guid> tripIds);
        Task<List<Destination>> GetDestinationsByTripId(Guid tripId);
        Task<Destination> GetDestinationByIdAsync(Guid id);
        Task CreateDestinationAsync(Destination destination);
        Task UpdateDestinationAsync(Destination destination);
        Task DeleteDestinationAsync(string destinationId);
    }
}
