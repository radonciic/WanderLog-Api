using MediatR;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class DeleteTripCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
    }

    public class DeleteTripCommandHandler(IUnitOfWork unitOfWork)
        : IRequestHandler<DeleteTripCommand, bool>
    {
        public async Task<bool> Handle(
            DeleteTripCommand request,
            CancellationToken cancellationToken)
        {
            await unitOfWork.Trips.DeleteTripAsync(request.Id);

            return true;
        }
    }
}