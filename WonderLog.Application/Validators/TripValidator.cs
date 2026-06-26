using FluentValidation;
using WonderLog.Application.Trips.Command;
using static WonderLog.Application.CreateTripCommandValidator;

namespace WonderLog.Application
{
    public class CreateTripCommandValidator : AbstractValidator<CreateTripCommand>
    {

        public static class ValidationHelpers
        {
            public static bool BeAValidDecimal(string? value)
            {
                return decimal.TryParse(value, out _);
            }
        }

        public CreateTripCommandValidator()
        {
            RuleFor(x => x.AccountId)
                .NotEmpty().WithMessage("AccountId je obavezan.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Naslov je obavezan.")
                .MaximumLength(150).WithMessage("Naslov može imati najviše 150 karaktera.");

            RuleFor(x => x.Category)
                .MaximumLength(50).WithMessage("Kategorija može imati najviše 50 karaktera.");

            RuleFor(x => x.Currency)
                .MaximumLength(10).WithMessage("Valuta može imati najviše 10 karaktera.");

            RuleFor(x => x.Status)
                .MaximumLength(30).WithMessage("Status može imati najviše 30 karaktera.");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("Datum početka je obavezan.");

            RuleFor(x => x.EndDate)
                .NotEmpty().WithMessage("Datum završetka je obavezan.")
                .GreaterThanOrEqualTo(x => x.StartDate)
                .WithMessage("Datum završetka mora biti isti ili nakon datuma početka.");

            RuleFor(x => x.PlannedBudget)
                .Must(ValidationHelpers.BeAValidDecimal)
                .When(x => !string.IsNullOrWhiteSpace(x.PlannedBudget))
                .WithMessage("Planirani budžet mora biti validan broj.");
        }
    }
    public class UpdateTripCommandValidator : AbstractValidator<UpdateTripCommand>
    {
        public UpdateTripCommandValidator()
        {

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Naslov je obavezan.")
                .MaximumLength(150).WithMessage("Naslov može imati najviše 150 karaktera.");

            RuleFor(x => x.Category)
                .MaximumLength(50).WithMessage("Kategorija može imati najviše 50 karaktera.");

            RuleFor(x => x.Currency)
                .MaximumLength(10).WithMessage("Valuta može imati najviše 10 karaktera.");

            RuleFor(x => x.Status)
                .MaximumLength(30).WithMessage("Status može imati najviše 30 karaktera.");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("Datum početka je obavezan.");

            RuleFor(x => x.EndDate)
                .NotEmpty().WithMessage("Datum završetka je obavezan.")
                .GreaterThanOrEqualTo(x => x.StartDate)
                .WithMessage("Datum završetka mora biti isti ili nakon datuma početka.");

            RuleFor(x => x.PlannedBudget)
                .Must(ValidationHelpers.BeAValidDecimal)
                .When(x => !string.IsNullOrWhiteSpace(x.PlannedBudget))
                .WithMessage("Planirani budžet mora biti validan broj.");
         }
    }
}