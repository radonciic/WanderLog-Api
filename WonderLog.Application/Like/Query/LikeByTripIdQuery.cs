using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class LikeByTripIdQuery : IRequest<List<Like>>
    {
        public Guid Id { get; set; }
    }

    public class LikeByTripIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<LikeByTripIdQuery, List<Like>>
    {
        public Task<List<Like>> Handle(LikeByTripIdQuery request, CancellationToken cancellationToken)
        {
            return unitOfWork.Likes.GetAllLikesByTripIdAsync(request.Id);
        }

    }
}
