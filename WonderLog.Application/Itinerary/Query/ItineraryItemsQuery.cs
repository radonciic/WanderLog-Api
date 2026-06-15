using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class ItineraryItemsQuery:IRequest<List<ItineraryItems>>
    {
    }

    public class ItineraryQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<ItineraryItemsQuery, List<ItineraryItems>>
    {
        public Task<List<ItineraryItems>> Handle(
            ItineraryItemsQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.ItineraryItems.GetAllItineraryItemsAsync();
        }
    }
}
