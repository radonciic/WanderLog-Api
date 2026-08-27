using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Application
{
    public class CreateCommentCommandValidator : AbstractValidator<CreateCommentCommand>
    {
        public CreateCommentCommandValidator()
        {
            RuleFor(x => x.CommentText)       
                .MaximumLength(200).WithMessage("Komentar moze imati najvise 200 karaktera.");

        }
    }
}
