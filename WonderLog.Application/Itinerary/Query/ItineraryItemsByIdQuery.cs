using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class ItineraryItemByIdQuery : IRequest<ItineraryItems>
    {
        public Guid Id { get; set; }
    }

    public class ItineraryItemByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<ItineraryItemByIdQuery, ItineraryItems>
    {
        public Task<ItineraryItems> Handle(ItineraryItemByIdQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.ItineraryItems.GetItineraryItemsByIdAsync(request.Id);
        }
    }
}