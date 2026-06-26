using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FluentValidation;

namespace WonderLog.Application
{
    public class CreateExpenseCommandValidator : AbstractValidator<CreateExpenseCommand>
    {
        public CreateExpenseCommandValidator()
        {
            RuleFor(x => x.TripId)
                .NotEmpty().WithMessage("TripId je obavezan.");

            RuleFor(x => x.Amount)
                .NotNull().WithMessage("Iznos je obavezan.")
                .GreaterThan(0).WithMessage("Iznos mora biti veći od nule.");

            RuleFor(x => x.Description)
                .MaximumLength(300).WithMessage("Opis može imati najviše 300 karaktera.");

            RuleFor(x => x.Date)
                .NotEmpty().WithMessage("Datum je obavezan.");

            RuleFor(x => x.Currency)
                .NotEmpty().WithMessage("Valuta je obavezna.")
                .MaximumLength(10).WithMessage("Valuta može imati najviše 10 karaktera.");

            RuleFor(x => x.Category)
                .NotEmpty().WithMessage("Kategorija je obavezna.")
                .MaximumLength(50).WithMessage("Kategorija može imati najviše 50 karaktera.");
        }
    }
    public class UpdateExpenseCommandValidator : AbstractValidator<UpdateExpenseCommand>
    {
        public UpdateExpenseCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id je obavezan.");

            RuleFor(x => x.TripId)
                .NotEmpty().WithMessage("TripId je obavezan.");
       
            RuleFor(x => x.Amount)
                .NotNull().WithMessage("Iznos je obavezan.")
                .GreaterThan(0).WithMessage("Iznos mora biti veći od nule.");

            RuleFor(x => x.Description)
                .MaximumLength(300).WithMessage("Opis može imati najviše 300 karaktera.").NotEmpty().WithMessage("Opis je obavezan");

            RuleFor(x => x.Date)
                .NotEmpty().WithMessage("Datum je obavezan.");

            RuleFor(x => x.Currency)
                .NotEmpty().WithMessage("Valuta je obavezna.")
                .MaximumLength(10).WithMessage("Valuta može imati najviše 10 karaktera.");

            RuleFor(x => x.Category)
                .NotEmpty().WithMessage("Kategorija je obavezna.")
                .MaximumLength(50).WithMessage("Kategorija može imati najviše 50 karaktera.");
        }
    }
}