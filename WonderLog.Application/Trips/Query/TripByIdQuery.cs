using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class TripByIdQuery : IRequest<Trip>
    {
        public Guid Id { get; set; }
    }
    public class TripByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<TripByIdQuery, Trip>
    {
        public Task<Trip> Handle(TripByIdQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.Trips.GetTripByIdAsync(request.Id);
        }
    }
}
