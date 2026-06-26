using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class CommentByAccountIdQuery : IRequest<List<Comment>>
    {
        public Guid Id { get; set; }
    }
    public class CommentByAccountIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<CommentByAccountIdQuery, List<Comment>>
    {
        public Task<List<Comment>> Handle(CommentByAccountIdQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.Comments.GetAllCommentsByAccountIdAsync(request.Id);
        }
    }
}
