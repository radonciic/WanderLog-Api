using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wonderlog.Core.Models.Repository;
using Wonderlog.Core.Models.Trips;

namespace Wonderlog.Core.Application.Trips.Command
{
    public class CreateTripCommandHandler(IUnitOfWork unitOfWork):IRequestHandler<CreateTripCommand, bool>
    {
        public async Task<bool> Handle(CreateTripCommand request, CancellationToken cancellationToken)
        {
            var item = request.Adapt<Trip>();
            await unitOfWork.Trips.CreateTripAsync(item);
            
            return true;
        }
    }
}
