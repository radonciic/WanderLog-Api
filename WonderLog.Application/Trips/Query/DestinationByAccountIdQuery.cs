using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application.Trips.Query
{
    public class DestinationByAccountIdQuery : IRequest<List<Destination>>
    {
        public Guid Id { get; set; }
    }
    public class DestinationByAccountIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<DestinationByAccountIdQuery, List<Destination>>
    {
        public Task<List<Destination>> Handle(DestinationByAccountIdQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.Destinations.GetAllDestinationsByAccountIdAsync(request.Id);
        }


    }
}
