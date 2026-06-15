using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Application;
using WonderLog.Domain;


namespace WonderLog.Application
{
    public class DestinationQuery:IRequest<List<Destination>>
    {
    }


    public class DestinationQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<DestinationQuery, List<Destination>>
    {
        public Task<List<Destination>> Handle(
            DestinationQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.Destinations.GetAllDestinationsAsync();
        }
    }
}
