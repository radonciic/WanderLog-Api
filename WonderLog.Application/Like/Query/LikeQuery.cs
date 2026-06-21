using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class LikeQuery : IRequest<List<Like>>
    {

    }
    public class LikeQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<LikeQuery, List<Like>>
    {
        public Task<List<Like>> Handle(
            LikeQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.Likes.GetAllLikesAsync();
        }
    }
}