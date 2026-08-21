using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace WonderLog.Application.Dto
{
    /// <summary>
    /// Podaci za kreiranje ili ažuriranje dnevnog unosa (dnevnik putovanja).
    /// </summary>
    public class DailyEntryCreateOrUpdateDto
    {
        /// <summary>ID unosa (prazan Guid pri kreiranju).</summary>
        public Guid Id { get; set; }

        /// <summary>ID putovanja kojem unos pripada.</summary>
        public Guid TripId { get; set; }

        /// <summary>Naslov dana.</summary>
        /// <example>Dan na plaži</example>
        public string? Title { get; set; }

        /// <summary>Opis dana.</summary>
        /// <example>Proveli smo dan na plaži i probali lokalnu hranu.</example>
        public string? Text { get; set; }

        /// <summary>Raspoloženje tog dana.</summary>
        /// <example>Odlično</example>
        public string? Mood { get; set; }

        /// <summary>Vremenske prilike tog dana.</summary>
        /// <example>Sunčano</example>
        public string? Weather { get; set; }

        /// <summary>Ukupan trošak tog dana.</summary>
        /// <example>45.50</example>
        public decimal? TotalCost { get; set; }

        /// <summary>Da li je unos vidljiv drugim korisnicima.</summary>
        public bool IsPublic { get; set; } = false;

        /// <summary>Datum unosa.</summary>
        /// <example>2026-08-15</example>
        public DateTime? Date { get; set; }

        /// <summary>Lista tagova pridruženih unosu (npr. #hrana, #priroda).</summary>
        /// <example>["hrana", "plaza"]</example>
        public List<string>? Tags { get; set; }

    }
}