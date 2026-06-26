using Mapster;
using MediatR;
using WonderLog.Application.Dto;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class DestinationByAccountIdQuery : IRequest<List<DestinationDto>>
    {
        public Guid Id { get; set; }
    }

    public class DestinationByAccountIdQueryHandler(IUnitOfWork unitOfWork)
        : IRequestHandler<DestinationByAccountIdQuery, List<DestinationDto>>
    {
        public async Task<List<DestinationDto>> Handle(DestinationByAccountIdQuery request, CancellationToken cancellationToken)
        {
            var destinations = await unitOfWork.Destinations.GetAllDestinationsByAccountIdAsync(request.Id);
            return destinations.Adapt<List<DestinationDto>>();
        }
    }
}