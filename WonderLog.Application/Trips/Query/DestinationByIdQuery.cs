using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class DestinationByIdQuery : IRequest<Destination>
    {
        public Guid Id { get; set; }
    }
    public class DestinationByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<DestinationByIdQuery, Destination>
    {
        public Task<Destination> Handle(DestinationByIdQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.Destinations.GetDestinationByIdAsync(request.Id);
        }
    }
}
