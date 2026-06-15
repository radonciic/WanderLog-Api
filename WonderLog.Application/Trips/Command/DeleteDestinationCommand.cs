using MediatR;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class DeleteDestinationCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
    }

    public class DeleteDestinationCommandHandler(IUnitOfWork unitOfWork)
        : IRequestHandler<DeleteDestinationCommand, bool>
    {
        public async Task<bool> Handle(
            DeleteDestinationCommand request,
            CancellationToken cancellationToken)
        {
            await unitOfWork.Destinations.DeleteDestinationAsync(request.Id.ToString());

            return true;
        }
    }
}