using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class DeleteLikeCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
    }
    public class DeleteLikeCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteLikeCommand, bool>
    {
        public async Task<bool> Handle(DeleteLikeCommand request, CancellationToken cancellationToken)
        {
            await unitOfWork.Likes.DeleteLikeAsync(request.Id);
            return true;
        }
    }
}
