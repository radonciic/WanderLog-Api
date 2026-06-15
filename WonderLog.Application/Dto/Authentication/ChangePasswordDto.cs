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
        [Required(ErrorMessage = "Passwort wird benötigt.")]
        public string? OldPassword { get; set; }
        [Required(ErrorMessage = "Passwort wird benötigt.")]
        [RegularExpression(@"^((?=.*[a-z])(?=.*[A-Z])(?=.*\d)).+$", ErrorMessage = "Die Länge des Passworts ist durch minimal 8 und maximal 16 Zeichen begrenzt und muss mindestens einen Großbuchstaben, einen Kleinbuchstaben und eine Ziffer oder ein Sonderzeichen beinhalten.")]
        [StringLength(16, MinimumLength = 7, ErrorMessage = "minimal 8")]
        [DataType(DataType.Password)]
        public string? NewPassword { get; set; }

        [Required(ErrorMessage = "Passwort muss bestätigt werden.")]
        [Compare(nameof(NewPassword), ErrorMessage = "Die Passwörter müssen übereinstimmen.")]
        public string? ConfirmPassword { get; set; }

        public string? Email { get; set; }
    }
}
