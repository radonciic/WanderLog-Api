using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class TripByAccountIdQuery : IRequest<List<Trip>>
    {
        public Guid Id { get; set; }
    }
    public class TripByAccountIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<TripByAccountIdQuery, List<Trip>>
    {
        public Task<List<Trip>> Handle(TripByAccountIdQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.Trips.GetAllTripsByAccountIdAsync(request.Id);
        }

       
    }
}
