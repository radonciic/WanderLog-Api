using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wonderlog.Core.Models.Trips;

namespace Wonderlog.Core.Models.Repository
{
    public interface ITripRepository
    {
        Task<List<Trip>> GetAllTripsAsync();
        Task CreateTripAsync(Trip trip);
    }
}
