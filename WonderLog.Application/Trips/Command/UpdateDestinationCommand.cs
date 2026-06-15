using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Application.Dto;
using WonderLog.Domain;

namespace WonderLog.Application.Trips.Command
{
    public class UpdateDestinationCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        public Guid TripId { get; set; }
        public int Order { get; set; }
        public string? Name { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
    public class UpdateDestinationCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateDestinationCommand, bool>
    {
        public async Task<bool> Handle(UpdateDestinationCommand request, CancellationToken cancellationToken)
        {
            var item = request.Adapt<Destination>();
            await unitOfWork.Destinations.UpdateDestinationAsync(item);

            return true;
        }

    }

}
