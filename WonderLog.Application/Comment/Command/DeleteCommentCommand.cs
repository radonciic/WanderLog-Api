using MediatR;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class DeleteCommentCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
    }
    public class DeleteCommentCommandHandler(IUnitOfWork unitOfWork)
        : IRequestHandler<DeleteCommentCommand, bool>
    {
        public async Task<bool> Handle(
            DeleteCommentCommand request,
            CancellationToken cancellationToken)
        {
            var comment = await unitOfWork.Comments
                .GetCommentByIdAsync(request.Id);

            if (comment == null)
                throw new Exception("Komentar ne postoji.");

            var trip = await unitOfWork.Trips
                .GetTripByIdAsync(comment.TripId);

            if (trip == null)
                throw new Exception("Objava ne postoji.");
        
            if (comment.AccountId != request.AccountId &&
                trip.AccountId != request.AccountId)
            {
                throw new UnauthorizedAccessException(
                    "Nemate pravo da obrišete ovaj komentar.");
            }

            await unitOfWork.Comments.DeleteCommentAsync(request.Id);

            return true;
        }
    }
}