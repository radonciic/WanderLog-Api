using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class CreateLikeCommand : IRequest<Guid>
    {
        public required string AccountId { get; set; }
        public Guid TripId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
    public class CreateLikeCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateLikeCommand, Guid>
    {
        public async Task<Guid> Handle(CreateLikeCommand request, CancellationToken cancellationToken)
        {
            var item = request.Adapt<Like>();
            item.Id = Guid.NewGuid();
            await unitOfWork.Likes.CreateLikeAsync(item);
            return item.Id;
        }
    }
}