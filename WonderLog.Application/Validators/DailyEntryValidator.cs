using FluentValidation;

namespace WonderLog.Application
{
    public class CreateDailyEntryCommandValidator : AbstractValidator<CreateDailyEntryCommand>
    {
        public CreateDailyEntryCommandValidator()
        {
            RuleFor(x => x.TripId)
                .NotEmpty().WithMessage("TripId je obavezan.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Naslov je obavezan.")
                .MaximumLength(150).WithMessage("Naslov može imati najviše 150 karaktera.");

            RuleFor(x => x.Text)
                .NotEmpty().WithMessage("Tekst unosa je obavezan.")
                .MaximumLength(5000).WithMessage("Tekst unosa može imati najviše 5000 karaktera.");

            RuleFor(x => x.Mood)
                .NotEmpty().WithMessage("Raspoloženje je obavezno.")
                .MaximumLength(30).WithMessage("Raspoloženje može imati najviše 30 karaktera.");

            RuleFor(x => x.Weather)
                .NotEmpty().WithMessage("Vrijeme je obavezno.")
                .MaximumLength(30).WithMessage("Vrijeme može imati najviše 30 karaktera.");

            RuleFor(x => x.TotalCost)
                .GreaterThanOrEqualTo(0)
                .When(x => x.TotalCost.HasValue)
                .WithMessage("Ukupan trošak ne može biti negativan.");

            RuleFor(x => x.Date)
                .NotEmpty().WithMessage("Datum unosa je obavezan.");
        }
    }

    public class UpdateDailyEntryCommandValidator : AbstractValidator<UpdateDailyEntryCommand>
    {
        public UpdateDailyEntryCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id je obavezan.");

            RuleFor(x => x.TripId)
                .NotEmpty().WithMessage("TripId je obavezan.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Naslov je obavezan.")
                .MaximumLength(150).WithMessage("Naslov može imati najviše 150 karaktera.");

            RuleFor(x => x.Text)
                .NotEmpty().WithMessage("Tekst unosa je obavezan.")
                .MaximumLength(5000).WithMessage("Tekst unosa može imati najviše 5000 karaktera.");

            RuleFor(x => x.Mood)
                .NotEmpty().WithMessage("Raspoloženje je obavezno.")
                .MaximumLength(30).WithMessage("Raspoloženje može imati najviše 30 karaktera.");

            RuleFor(x => x.Weather)
                .NotEmpty().WithMessage("Vrijeme je obavezno.")
                .MaximumLength(30).WithMessage("Vrijeme može imati najviše 30 karaktera.");

            RuleFor(x => x.TotalCost)
                .GreaterThanOrEqualTo(0)
                .When(x => x.TotalCost.HasValue)
                .WithMessage("Ukupan trošak ne može biti negativan.");

            RuleFor(x => x.Date)
                .NotEmpty().WithMessage("Datum unosa je obavezan.");
        }
    }
}