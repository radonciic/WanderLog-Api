using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class TripQuery: IRequest<List<Trip>>
    {
       
    }
    public class TripQueryHandler(IUnitOfWork unitOfWork): IRequestHandler<TripQuery, List<Trip>>
    {
        public Task<List<Trip>> Handle(
            TripQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.Trips.GetAllTripsAsync();
        }
    }
}
