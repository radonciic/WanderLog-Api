using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class CommentByIdQuery : IRequest<Comment>
    {
        public Guid Id { get; set; }
    }
    public class CommentByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<CommentByIdQuery, Comment>
    {
        public Task<Comment> Handle(CommentByIdQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.Comments.GetCommentByIdAsync(request.Id);
        }
    }
}
