using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Application.Dto;
using WonderLog.Domain;

namespace WonderLog.Application.Trips.Query
{

    public class ItineraryItemsByDestinationIdQuery : IRequest<List<ItineraryDto>>
    {
        public Guid DestinationId { get; set; }
    }

    public class ItineraryItemsByDestinationIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<ItineraryItemsByDestinationIdQuery, List<ItineraryDto>>
    {
        public async Task<List<ItineraryDto>> Handle(ItineraryItemsByDestinationIdQuery request, CancellationToken cancellationToken)
        {
            var destinations = await unitOfWork.ItineraryItems.GetItineraryByDestinationId(request.DestinationId);
            return destinations.Adapt<List<ItineraryDto>>();
        }
    }
}
