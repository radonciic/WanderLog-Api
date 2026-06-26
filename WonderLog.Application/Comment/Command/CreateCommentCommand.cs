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
    public class CreateCommentCommand : IRequest<bool>
    {
        public Guid AccountId { get; set; }
        public Guid TripId { get; set; }
        public string? CommentText { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
    public class CreateCommentCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateCommentCommand, bool>
    {
        public async Task<bool> Handle(CreateCommentCommand request, CancellationToken cancellationToken)
        {
            var item = request.Adapt<Comment>();
            item.Id = Guid.NewGuid();
            await unitOfWork.Comments.CreateCommentAsync(item);
            return true;
        }
    }
}