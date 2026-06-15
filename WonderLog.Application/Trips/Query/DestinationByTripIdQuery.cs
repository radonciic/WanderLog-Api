using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Application.Dto;
using WonderLog.Domain;

namespace WonderLog.Application
{

    public class DestinationByTripIdQuery : IRequest<List<DestinationDto>>
    {
        public Guid TripId { get; set; }
    }

    public class DestinationByTripIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<DestinationByTripIdQuery, List<DestinationDto>>
    {
        public async Task<List<DestinationDto>> Handle(DestinationByTripIdQuery request, CancellationToken cancellationToken)
        {
            var destinations = await unitOfWork.Destinations.GetDestinationsByTripId(request.TripId);
            return destinations.Adapt<List<DestinationDto>>();
        }
    }
}
