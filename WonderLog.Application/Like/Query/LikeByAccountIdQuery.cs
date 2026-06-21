using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class LikeByAccountIdQuery : IRequest<List<Like>>
    {
        public Guid Id { get; set; }
    }

    public class LikeByAccountIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<LikeByAccountIdQuery, List<Like>>
    {
        public Task<List<Like>> Handle(LikeByAccountIdQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.Likes.GetAllLikesByAccountIdAsync(request.Id);
        }


    }
}
