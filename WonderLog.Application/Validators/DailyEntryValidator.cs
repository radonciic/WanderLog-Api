using FluentValidation;

namespace WonderLog.Application
{
    public class CreateDailyEntryCommandValidator : AbstractValidator<CreateDailyEntryCommand>
    {
        public CreateDailyEntryCommandValidator()
        {
            RuleFor(x => x.TripId)
                .NotEmpty().WithMessage("Odaberite putovanje.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Naslov je obavezan.")
                .MaximumLength(100).WithMessage("Naslov može imati najviše 100 karaktera.");

            RuleFor(x => x.Text)
                .NotEmpty().WithMessage("Tekst unosa je obavezan.")
                .MaximumLength(5000).WithMessage("Tekst unosa može imati najviše 5000 karaktera.");

            //RuleFor(x => x.TotalCost)
            //    .GreaterThan(0m)
            //    .WithMessage("Planirani trošak ne može biti negativan.");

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
                .MaximumLength(100).WithMessage("Naslov može imati najviše 100 karaktera.");

            RuleFor(x => x.Text)
                .NotEmpty().WithMessage("Tekst unosa je obavezan.")
                .MaximumLength(5000).WithMessage("Tekst unosa može imati najviše 5000 karaktera.");

            //RuleFor(x => x.TotalCost)
            //    .GreaterThan(0m)
            //    .WithMessage("Ukupan trošak ne može biti negativan.");

            RuleFor(x => x.Date)
                .NotEmpty().WithMessage("Datum unosa je obavezan.");
        }
    }
}