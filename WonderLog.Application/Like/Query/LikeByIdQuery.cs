using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class LikeByIdQuery : IRequest<Like>
    {
        public Guid Id { get; set; }
    }
    public class LikeByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<LikeByIdQuery, Like>
    {
        public Task<Like> Handle(LikeByIdQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.Likes.GetLikeByIdAsync(request.Id);
        }
    }
}
