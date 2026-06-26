using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class UpdateCommentCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        public string? CommentText { get; set; }
    }
    public class UpdateCommentCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateCommentCommand, bool>
    {
        public async Task<bool> Handle(UpdateCommentCommand request, CancellationToken cancellationToken)
        {
            var existing = await unitOfWork.Comments.GetCommentByIdAsync(request.Id);
            if (existing is null)
                return false;

            existing.CommentText = request.CommentText;
            await unitOfWork.Comments.UpdateCommentAsync(existing);
            return true;
        }
    }
}
