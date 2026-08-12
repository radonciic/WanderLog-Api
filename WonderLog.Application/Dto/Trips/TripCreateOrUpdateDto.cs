using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace WonderLog.Application.Dto
{
    /// <summary>
    /// Podaci za kreiranje ili ažuriranje putovanja.
    /// </summary>
    public class TripCreateOrUpdateDto
    {
        /// <summary>ID putovanja (prazan Guid pri kreiranju).</summary>
        public Guid Id { get; set; }

        /// <summary>ID naloga vlasnika putovanja.</summary>
        public Guid AccountId { get; set; }

        /// <summary>Naziv putovanja.</summary>
        /// <example>Letovanje u Grčkoj</example>
        public string? Title { get; set; }

        /// <summary>Kategorija putovanja.</summary>
        /// <example>Odmor</example>
        public string? Category { get; set; }

        /// <summary>Valuta u kojoj se prati budžet.</summary>
        /// <example>EUR</example>
        public string? Currency { get; set; }

        /// <summary>Planirani budžet za putovanje.</summary>
        /// <example>500</example>
        public decimal? PlannedBudget { get; set; }

        /// <summary>Status putovanja.</summary>
        /// <example>Planirano</example>
        public string? Status { get; set; }

        /// <summary>Da li je putovanje vidljivo drugim korisnicima.</summary>
        public bool IsPublic { get; set; } = false;

        /// <summary>Datum početka putovanja.</summary>
        /// <example>2026-08-15</example>
        public DateTime? StartDate { get; set; }

        /// <summary>Datum završetka putovanja.</summary>
        /// <example>2026-08-22</example>
        public DateTime? EndDate { get; set; }
    }
}