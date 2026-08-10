using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Application.Trips.Command;

namespace WonderLog.Application
{
    public class CreateDestinationCommandValidator : AbstractValidator<CreateDestinationCommand>
    {
        public CreateDestinationCommandValidator()
        {
            
            RuleFor(x => x.Order)
                .GreaterThanOrEqualTo(0).WithMessage("Redoslijed ne može biti negativan.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Naziv destinacije je obavezan.")
                .MaximumLength(100).WithMessage("Naziv može imati najviše 100 karaktera.");

            RuleFor(x => x.Country)
                 .NotEmpty().WithMessage("Naziv države je obavezan.")
                .MaximumLength(100).WithMessage("Naziv države može imati najviše 100 karaktera.");

            RuleFor(x => x.City)
                 .NotEmpty().WithMessage("Naziv grada je obavezan.")
                .MaximumLength(100).WithMessage("Naziv grada može imati najviše 100 karaktera.");

            RuleFor(x => x.EndDate)
                .GreaterThanOrEqualTo(x => x.StartDate)
                .When(x => x.StartDate.HasValue && x.EndDate.HasValue)
                .WithMessage("Datum završetka mora biti isti ili nakon datuma početka.");
        }

    }
    public class UpdateDestinationCommandValidator : AbstractValidator<UpdateDestinationCommand>
    {
        public UpdateDestinationCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id je obavezan.");

            RuleFor(x => x.TripId)
                .NotEmpty().WithMessage("TripId je obavezan.");

            RuleFor(x => x.Order)
                .GreaterThanOrEqualTo(0).WithMessage("Redoslijed ne može biti negativan.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Naziv destinacije je obavezan.")
                .MaximumLength(100).WithMessage("Naziv može imati najviše 100 karaktera.");

            RuleFor(x => x.Country)
                .MaximumLength(100).WithMessage("Naziv države može imati najviše 100 karaktera.");

            RuleFor(x => x.City)
                .MaximumLength(100).WithMessage("Naziv grada može imati najviše 100 karaktera.");

            RuleFor(x => x.EndDate)
                .GreaterThanOrEqualTo(x => x.StartDate)
                .When(x => x.StartDate.HasValue && x.EndDate.HasValue)
                .WithMessage("Datum završetka mora biti isti ili nakon datuma početka.");
        }
    }
}
