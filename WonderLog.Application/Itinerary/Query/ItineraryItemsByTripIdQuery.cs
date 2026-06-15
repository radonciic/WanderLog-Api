using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Application.Dto;
using WonderLog.Domain;

public class ItineraryItemsByTripIdQuery : IRequest<List<ItineraryDto>>
{
    public Guid TripId { get; set; }
}

public class ItineraryItemsByTripIdQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<ItineraryItemsByTripIdQuery, List<ItineraryDto>>
{
    public async Task<List<ItineraryDto>> Handle(ItineraryItemsByTripIdQuery request, CancellationToken cancellationToken)
    {
        var items = await unitOfWork.ItineraryItems.GetItineraryByTripId(request.TripId);
        return items.Adapt<List<ItineraryDto>>();
    }
}