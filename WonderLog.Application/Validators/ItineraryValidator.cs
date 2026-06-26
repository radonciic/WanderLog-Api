using FluentValidation;

namespace WonderLog.Application
{
    public class CreateItineraryCommandValidator : AbstractValidator<CreateItineraryItemsCommand>
    {
        public CreateItineraryCommandValidator()
        {
            RuleFor(x => x.DestinationId)
                .NotEmpty().WithMessage("DestinationId je obavezan.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Naslov je obavezan.")
                .MaximumLength(150).WithMessage("Naslov može imati najviše 150 karaktera.");

            RuleFor(x => x.Type)
                .MaximumLength(50).WithMessage("Kategorija može imati najviše 50 karaktera.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Opis je obavezan.")
                .MaximumLength(300).WithMessage("Opis može imati najviše 300 karaktera.");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("Datum početka je obavezan.");

            RuleFor(x => x.EndDate)
                .NotEmpty().WithMessage("Datum završetka je obavezan.")
                .GreaterThanOrEqualTo(x => x.StartDate)
                .WithMessage("Datum završetka mora biti isti ili nakon datuma početka.");

            RuleFor(x => x.DurationTime)
                .GreaterThan(0)
                .When(x => x.DurationTime.HasValue)
                .WithMessage("Trajanje mora biti veće od nule.");

            RuleFor(x => x.EstimatedCost)
                .GreaterThanOrEqualTo(0)
                .When(x => x.EstimatedCost.HasValue)
                .WithMessage("Procijenjeni trošak ne može biti negativan.");

            RuleFor(x => x.Url)
                .MaximumLength(500).WithMessage("URL može imati najviše 500 karaktera.");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Napomene mogu imati najviše 500 karaktera.");

            RuleFor(x => x.ReservationNum)
                .GreaterThan(0)
                .When(x => x.ReservationNum.HasValue)
                .WithMessage("Broj rezervacije mora biti veći od nule.");
        }
    }

    public class UpdateItineraryCommandValidator : AbstractValidator<UpdateItineraryItemsCommand>
    {
        public UpdateItineraryCommandValidator()
        {
            RuleFor(x => x.DestinationId)
                .NotEmpty().WithMessage("DestinationId je obavezan.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Naslov je obavezan.")
                .MaximumLength(150).WithMessage("Naslov može imati najviše 150 karaktera.");

            RuleFor(x => x.Type)
                .MaximumLength(50).WithMessage("Kategorija može imati najviše 50 karaktera.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Opis je obavezan.")
                .MaximumLength(300).WithMessage("Opis može imati najviše 300 karaktera.");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("Datum početka je obavezan.");

            RuleFor(x => x.EndDate)
                .NotEmpty().WithMessage("Datum završetka je obavezan.")
                .GreaterThanOrEqualTo(x => x.StartDate)
                .WithMessage("Datum završetka mora biti isti ili nakon datuma početka.");

            RuleFor(x => x.DurationTime)
                .GreaterThan(0)
                .When(x => x.DurationTime.HasValue)
                .WithMessage("Trajanje mora biti veće od nule.");

            RuleFor(x => x.EstimatedCost)
                .GreaterThanOrEqualTo(0)
                .When(x => x.EstimatedCost.HasValue)
                .WithMessage("Procijenjeni trošak ne može biti negativan.");

            RuleFor(x => x.Url)
                .MaximumLength(500).WithMessage("URL može imati najviše 500 karaktera.");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Napomene mogu imati najviše 500 karaktera.");

            RuleFor(x => x.ReservationNum)
                .GreaterThan(0)
                .When(x => x.ReservationNum.HasValue)
                .WithMessage("Broj rezervacije mora biti veći od nule.");
        }
    }
}