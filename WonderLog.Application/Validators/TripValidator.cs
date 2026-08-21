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
                .MaximumLength(50).WithMessage("Kategorija može imati najviše 50 karaktera.");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status je obavezan.")
                .MaximumLength(30).WithMessage("Status može imati najviše 30 karaktera.");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("Datum početka je obavezan.");

            RuleFor(x => x.EndDate)
                .NotEmpty().WithMessage("Datum završetka je obavezan.")
                .GreaterThanOrEqualTo(x => x.StartDate)
                .WithMessage("Datum završetka mora biti isti ili nakon datuma početka.");

            RuleFor(x => x.PlannedBudget)
                .GreaterThan(0m).WithMessage("Planirani budžet mora biti veći od 0.")
                .When(x => x.PlannedBudget.HasValue);

            RuleFor(x => x.Currency)
                .NotEmpty().WithMessage("Valuta je obavezna kada je unet planirani budžet.")
                .When(x => x.PlannedBudget.HasValue);

            RuleFor(x => x.Currency)
                .MaximumLength(10).WithMessage("Valuta može imati najviše 10 karaktera.");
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
                .MaximumLength(50).WithMessage("Kategorija može imati najviše 50 karaktera.");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status je obavezan.")
                .MaximumLength(30).WithMessage("Status može imati najviše 30 karaktera.");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("Datum početka je obavezan.");

            RuleFor(x => x.EndDate)
                .NotEmpty().WithMessage("Datum završetka je obavezan.")
                .GreaterThanOrEqualTo(x => x.StartDate)
                .WithMessage("Datum završetka mora biti isti ili nakon datuma početka.");

            RuleFor(x => x.PlannedBudget)
                .GreaterThan(0m).WithMessage("Planirani budžet mora biti veći od 0.")
                .When(x => x.PlannedBudget.HasValue);

            RuleFor(x => x.Currency)
                .NotEmpty().WithMessage("Valuta je obavezna kada je unet planirani budžet.")
                .When(x => x.PlannedBudget.HasValue);

            RuleFor(x => x.Currency)
                .MaximumLength(10).WithMessage("Valuta može imati najviše 10 karaktera.");
        }
    }
}