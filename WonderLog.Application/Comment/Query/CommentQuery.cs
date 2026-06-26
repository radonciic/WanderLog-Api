using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class CommentQuery : IRequest<List<Comment>>
    {
    }
    public class CommentQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<CommentQuery, List<Comment>>
    {
        public Task<List<Comment>> Handle(CommentQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.Comments.GetAllCommentsAsync();
        }
    }
}
