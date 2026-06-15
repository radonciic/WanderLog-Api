using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace WonderLog.Application.Dto
{
    public class ResetPasswordDto
    {
        public string? Email { get; set; }
        [Required(ErrorMessage = "Pflichtfeld")]
        [RegularExpression(@"(?=.*\d)(?=.*[a-z])(?=.*[A-Z]).*", ErrorMessage = "Das Passwort muss mindestens 7 Zeichen lang sein und mindestens einen Großbuchstaben und eine Zahl enthalten!")]
        [StringLength(16, MinimumLength = 7, ErrorMessage = "Mindestens 7")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = null!;
        [Required(ErrorMessage = "Pflichtfeld")]
        [Compare(nameof(NewPassword), ErrorMessage = "Passwörter stimmen nicht überein")]
        public string ConfirmPassword { get; set; } = null!;
        public string? ResetPasswordToken { get; set; }
    }
}
