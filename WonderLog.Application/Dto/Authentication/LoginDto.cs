using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace WonderLog.Application.Dto
{
    public class LoginDto
    {
        [Required(ErrorMessage = "E-Mail-Adresse wird benötigt!")]
        [EmailAddress(ErrorMessage = "E-Mail-Adresse ist ungültig!")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Passwort wird benötigt.")]
        public string? Password { get; set; }
    }
}
