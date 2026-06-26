using Mapster;
using MediatR;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class CreateDestinationCommand : IRequest<bool>
    {
        public Guid TripId { get; set; }
        public int Order { get; set; }
        public required string Name { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class CreateDestinationCommandHandler(IUnitOfWork unitOfWork, IGeocodingService geocodingService)
        : IRequestHandler<CreateDestinationCommand, bool>
    {
        public async Task<bool> Handle(CreateDestinationCommand request, CancellationToken cancellationToken)
        {
            var item = request.Adapt<Destination>();

            if (!string.IsNullOrWhiteSpace(request.City) && !string.IsNullOrWhiteSpace(request.Country))
            {
                var coordinates = await geocodingService.GetCoordinatesAsync($"{request.City}, {request.Country}");

                if (coordinates is not null)
                {
                    item.Latitude = coordinates.Latitude;
                    item.Longitude = coordinates.Longitude;
                }
            }

            await unitOfWork.Destinations.CreateDestinationAsync(item);
            return true;
        }
    }
}