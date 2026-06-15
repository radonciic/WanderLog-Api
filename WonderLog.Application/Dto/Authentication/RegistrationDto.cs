using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Application.Dto
{
    public class RegistrationDto
    {
        public string? Email { get; set; }
        [Required(ErrorMessage = "Pflichtfeld")]
        [RegularExpression(@"(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*\W).*",
        ErrorMessage =
            "Das Passwort muss zwischen 7 und 16 Zeichen lang sein und mindestens einen Großbuchstaben, eine Zahl und ein Sonderzeichen (.,%,&,/) enthalten")]
        [StringLength(16, MinimumLength = 7, ErrorMessage = "Mindestens 7 und maximal 16")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
        [Required(ErrorMessage = "Pflichtfeld")]
        [Compare(nameof(Password), ErrorMessage = "Passwörter stimmen nicht überein")]
        public string ConfirmPassword { get; set; } = null!;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Sex { get; set; }
        public DateTime? DateOfBirth { get; set; } 
        public string? MobileNumber { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
        public string? PostalCode { get; set; }
        public Guid? CompanyId { get; set; }

    }
}
