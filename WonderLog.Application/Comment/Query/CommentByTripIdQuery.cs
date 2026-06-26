using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class CommentByTripIdQuery : IRequest<List<Comment>>
    {
        public Guid Id { get; set; }
    }
    public class CommentByTripIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<CommentByTripIdQuery, List<Comment>>
    {
        public Task<List<Comment>> Handle(CommentByTripIdQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.Comments.GetAllCommentsByTripIdAsync(request.Id);
        }
    }
}
