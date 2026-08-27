using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Application.Dto
{
    public class ChangePasswordDto
    {
        [Required(ErrorMessage = "Lozinka je obavezna.")]
        public string? OldPassword { get; set; }

        [Required(ErrorMessage = "Lozinka je obavezna.")]
        [RegularExpression(@"^((?=.*[a-z])(?=.*[A-Z])(?=.*\d)).+$",
            ErrorMessage = "Lozinka mora imati najmanje 8 i najviše 16 znakova i mora sadržati najmanje jedno veliko slovo, jedno malo slovo i jednu cifru ili specijalni znak.")]
        [StringLength(16, MinimumLength = 7, ErrorMessage = "Minimum 8 znakova.")]
        [DataType(DataType.Password)]
        public string? NewPassword { get; set; }

        [Required(ErrorMessage = "Lozinka mora biti potvrđena.")]
        [Compare(nameof(NewPassword), ErrorMessage = "Lozinke moraju biti iste.")]
        public string? ConfirmPassword { get; set; }

        public string? Email { get; set; }
    }
}
