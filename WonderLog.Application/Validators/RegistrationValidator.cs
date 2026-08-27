using FluentValidation;

namespace WonderLog.Application
{
    public class RegistrationCommandValidator : AbstractValidator<RegistrationCommand>
    {
        public RegistrationCommandValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("Ime je obavezno.")
                .MaximumLength(50).WithMessage("Ime može imati najviše 50 karaktera.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Prezime je obavezno.")
                .MaximumLength(50).WithMessage("Prezime može imati najviše 50 karaktera.");

            RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email je obavezan.")
            .Matches(@"^[^\s@]+@[^\s@]+\.[^\s@]+$").WithMessage("Email nije validnog formata (npr. ime@domen.com).");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Lozinka je obavezna.")
                .Length(7, 16).WithMessage("Lozinka mora imati između 7 i 16 karaktera.")
                .Matches(@"[A-Z]").WithMessage("Lozinka mora sadržati bar jedno veliko slovo.")
                .Matches(@"[a-z]").WithMessage("Lozinka mora sadržati bar jedno malo slovo.")
                .Matches(@"\d").WithMessage("Lozinka mora sadržati bar jednu cifru.");

            RuleFor(x => x.ConfirmPassword)
                .Equal(x => x.Password).WithMessage("Lozinke se ne podudaraju.");
        }
    }
}