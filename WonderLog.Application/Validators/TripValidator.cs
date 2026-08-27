using FluentValidation;
using WonderLog.Application.Trips.Command;

namespace WonderLog.Application
{
    public class CreateTripCommandValidator : AbstractValidator<CreateTripCommand>
    {
        public CreateTripCommandValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Naslov je obavezan.")
                .Length(2, 100).WithMessage("Naslov mora imati između 2 i 100 karaktera.");

            RuleFor(x => x.Category)
                .NotEmpty().WithMessage("Kategorija je obavezna.")
                .MaximumLength(20).WithMessage("Kategorija može imati najviše 20 karaktera.");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status je obavezan.")
                .MaximumLength(20).WithMessage("Status može imati najviše 20 karaktera.");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("Datum početka je obavezan.");

            RuleFor(x => x.EndDate)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Datum završetka je obavezan.")
                .GreaterThan(x => x.StartDate)
                .WithMessage("Datum završetka mora biti nakon datuma početka.");

            RuleFor(x => x.PlannedBudget)
                .NotNull().WithMessage("Planirani budžet je obavezan.")
                .GreaterThan(0m).WithMessage("Planirani budžet mora biti veći od 0.");

            RuleFor(x => x.Currency)
                .NotEmpty().WithMessage("Valuta je obavezna.");
        }
    }

    public class UpdateTripCommandValidator : AbstractValidator<UpdateTripCommand>
    {
        public UpdateTripCommandValidator()
        {
            RuleFor(x => x.Title)
              .NotEmpty().WithMessage("Naslov je obavezan.")
              .Length(2, 100).WithMessage("Naslov mora imati između 2 i 100 karaktera.");

            RuleFor(x => x.Category)
                .NotEmpty().WithMessage("Kategorija je obavezna.")
                .MaximumLength(20).WithMessage("Kategorija može imati najviše 20 karaktera.");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status je obavezan.")
                .MaximumLength(20).WithMessage("Status može imati najviše 20 karaktera.");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("Datum početka je obavezan.");

            RuleFor(x => x.EndDate)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Datum završetka je obavezan.")
                .GreaterThan(x => x.StartDate)
                .WithMessage("Datum završetka mora biti nakon datuma početka.");

            RuleFor(x => x.PlannedBudget)
                .NotNull().WithMessage("Planirani budžet je obavezan.")
                .GreaterThan(0m).WithMessage("Planirani budžet mora biti veći od 0.");

            RuleFor(x => x.Currency)
                .NotEmpty().WithMessage("Valuta je obavezna.");
        }
    }
}