using Mapster;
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
    public class CreateDestinationCommand:IRequest<bool>
    {
        public Guid TripId { get; set; }
        public int Order { get; set; }
        public required string Name { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public class CreateDestinationCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateDestinationCommand, bool>
        {
            public async Task<bool> Handle(CreateDestinationCommand request, CancellationToken cancellationToken)
            {
                var item = request.Adapt<Destination>();
                await unitOfWork.Destinations.CreateDestinationAsync(item);

                return true;
            }
        }

    }
}
