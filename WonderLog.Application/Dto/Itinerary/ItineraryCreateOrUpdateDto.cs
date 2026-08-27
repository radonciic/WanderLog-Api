using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;
namespace WonderLog.Application.Dto
{
    /// <summary>
    /// Podaci za kreiranje ili ažuriranje stavke itinerera (znamenitost, restoran, prevoz, smeštaj...).
    /// </summary>
    public class ItineraryCreateOrUpdateDto
    {
        /// <summary>ID stavke (prazan Guid pri kreiranju).</summary>
        public Guid Id { get; set; }

        /// <summary>ID destinacije kojoj stavka pripada.</summary>
        public Guid? DestinationId { get; set; }

        /// <summary>Tip stavke (npr. "Znamenitost", "Restoran", "Prevoz", "Smeštaj").</summary>
        /// <example>Restoran</example>
        public string? Type { get; set; }

        /// <summary>Naziv stavke.</summary>
        /// <example>Taverna kod Nikosa</example>
        public string? Title { get; set; }

        /// <summary>Opis stavke.</summary>
        /// <example>Preporučena tradicionalna grčka kuhinja.</example>
        public string? Description { get; set; }

        /// <summary>Datum i vreme početka.</summary>
        /// <example>2026-08-15T19:00:00</example>
        public DateTime? StartDate { get; set; }

        /// <summary>Datum i vreme završetka.</summary>
        /// <example>2026-08-15T21:00:00</example>
        public DateTime? EndDate { get; set; }

        /// <summary>Trajanje u minutima.</summary>
        /// <example>120</example>
        public int? DurationTime { get; set; }

        /// <summary>Procenjeni trošak.</summary>
        /// <example>30.00</example>
        public decimal? EstimatedCost { get; set; }

        /// <summary>Lokacija (adresa ili naziv mesta).</summary>
        /// <example>Fira, Santorini</example>
        public string? Location { get; set; }

        /// <summary>Dodatne beleške.</summary>
        /// <example>Rezervisati sto unapred.</example>
        public string? Notes { get; set; }

        /// <summary>Link ka stranici (npr. sajt restorana ili rezervacije).</summary>
        /// <example>https://example.com</example>
        public string? Url { get; set; }

        /// <summary>Broj rezervacije, ako postoji.</summary>
        /// <example>BK-2026-88421</example>
        public string? ReservationNum { get; set; }
    }
}