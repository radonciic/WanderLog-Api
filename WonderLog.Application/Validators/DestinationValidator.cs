using FluentValidation;
using WonderLog.Application.Trips.Command;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class CreateDestinationCommandValidator : AbstractValidator<CreateDestinationCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateDestinationCommandValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.TripId)
                .NotEmpty().WithMessage("TripId je obavezan.");

            RuleFor(x => x.Order)
                .GreaterThan(0).WithMessage("Redosled mora biti veći od nule.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Naziv destinacije je obavezan.")
                .Length(2, 100).WithMessage("Naslov mora imati između 2 i 100 karaktera.");

            RuleFor(x => x.Country)
                .NotEmpty().WithMessage("Naziv države je obavezan.")
                .MaximumLength(100).WithMessage("Naziv države može imati najviše 100 karaktera.");

            RuleFor(x => x.City)
                .NotEmpty().WithMessage("Naziv grada je obavezan.")
                .MaximumLength(100).WithMessage("Naziv grada može imati najviše 100 karaktera.");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("Datum početka je obavezan.");

            RuleFor(x => x.EndDate)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Datum završetka je obavezan.")
                .GreaterThan(x => x.StartDate).WithMessage("Datum završetka mora biti nakon datuma početka.");

            // provera da li destinacija upada u opseg putovanja
            RuleFor(x => x)
                .CustomAsync(async (command, context, cancellationToken) =>
                {
                    var trip = await _unitOfWork.Trips.GetTripByIdAsync(command.TripId);

                    if (trip is null)
                    {
                        context.AddFailure(nameof(command.TripId), "Putovanje sa datim TripId ne postoji.");
                        return;
                    }

                    if (command.StartDate.Date < trip.StartDate.Date || command.StartDate.Date > trip.EndDate.Date)
                    {
                        context.AddFailure(nameof(command.StartDate),
                            $"Datum početka destinacije mora biti između {trip.StartDate:dd.MM.yyyy} i {trip.EndDate:dd.MM.yyyy}.");
                    }

                    if (command.EndDate.Date < trip.StartDate.Date || command.EndDate.Date > trip.EndDate.Date)
                    {
                        context.AddFailure(nameof(command.EndDate),
                            $"Datum završetka destinacije mora biti između {trip.StartDate:dd.MM.yyyy} i {trip.EndDate:dd.MM.yyyy}.");
                    }
                });
        }

    }
    public class UpdateDestinationCommandValidator : AbstractValidator<UpdateDestinationCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateDestinationCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id je obavezan.");

            RuleFor(x => x.TripId)
                .NotEmpty().WithMessage("TripId je obavezan.");

            RuleFor(x => x.Order)
                .GreaterThanOrEqualTo(0).WithMessage("Redosled ne može biti negativan.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Naziv destinacije je obavezan.")
                .MaximumLength(100).WithMessage("Naziv može imati najviše 100 karaktera.");

            RuleFor(x => x.Country)
                .MaximumLength(100).WithMessage("Naziv države može imati najviše 100 karaktera.");

            RuleFor(x => x.City)
                .MaximumLength(100).WithMessage("Naziv grada može imati najviše 100 karaktera.");

            RuleFor(x => x.StartDate)
               .NotEmpty().WithMessage("Datum početka je obavezan.");

            RuleFor(x => x.EndDate)
                .NotEmpty().WithMessage("Datum završetka je obavezan.")
                .GreaterThanOrEqualTo(x => x.StartDate)
                .When(x => x.StartDate.HasValue && x.EndDate.HasValue)
                .WithMessage("Datum završetka mora biti isti ili nakon datuma početka.");

            RuleFor(x => x)
                .CustomAsync(async (command, context, cancellationToken) =>
                    {
                        var trip = await _unitOfWork.Trips.GetTripByIdAsync(command.TripId);

                        if (trip is null)
                        {
                            context.AddFailure(nameof(command.TripId), "Putovanje sa datim TripId ne postoji.");
                            return;
                        }

                        if (command.StartDate.HasValue &&
                            (command.StartDate.Value.Date < trip.StartDate.Date || command.StartDate.Value.Date > trip.EndDate.Date))
                        {
                            context.AddFailure(nameof(command.StartDate),
                                $"Datum početka destinacije mora biti između {trip.StartDate:dd.MM.yyyy} i {trip.EndDate:dd.MM.yyyy}.");
                        }

                        if (command.EndDate.HasValue &&
                            (command.EndDate.Value.Date < trip.StartDate.Date || command.EndDate.Value.Date > trip.EndDate.Date))
                        {
                            context.AddFailure(nameof(command.EndDate),
                                $"Datum završetka destinacije mora biti između {trip.StartDate:dd.MM.yyyy} i {trip.EndDate:dd.MM.yyyy}.");
                        }
                    });
        }
    }
}
