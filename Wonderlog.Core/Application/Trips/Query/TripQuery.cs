using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wonderlog.Core.Models.Repository;
using Wonderlog.Core.Models.Trips;

namespace Wonderlog.Core.Application.Trips.Query
{
    public class TripQuery: IRequest<List<Trip>>
    {
        public class ToDoItemQuery:IRequest<List<Trip>>
        {
        }
    }
    public class TripQueryHandler(IUnitOfWork unitOfWork): IRequestHandler<TripQuery, List<Trip>>
    {
        public Task<List<Trip>> Handle(
            TripQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.Trips.GetAllTripsAsync();
        }
    }
}
