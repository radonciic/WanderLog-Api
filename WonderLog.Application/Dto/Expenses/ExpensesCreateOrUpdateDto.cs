using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Application.Dto;
namespace WonderLog.Application
{
    /// <summary>
    /// Podaci za kreiranje ili ažuriranje troška u okviru putovanja.
    /// </summary>
    public class ExpensesCreateOrUpdateDto
    {
        /// <summary>ID troška (prazan Guid pri kreiranju).</summary>
        public Guid Id { get; set; }

        /// <summary>ID putovanja kojem trošak pripada.</summary>
        public Guid TripId { get; set; }

        /// <summary>ID dnevnog unosa kojem trošak pripada (opciono).</summary>
        public Guid? DailyEntryId { get; set; }

        /// <summary>ID destinacije kojoj trošak pripada (opciono).</summary>
        public Guid? DestinationId { get; set; }

        /// <summary>Iznos troška u originalnoj valuti.</summary>
        /// <example>25.00</example>
        public decimal? Amount { get; set; }

        /// <summary>Opis troška.</summary>
        /// <example>Večera u restoranu</example>
        public string? Description { get; set; }

        /// <summary>Datum kada je trošak nastao.</summary>
        /// <example>2026-08-15</example>
        public DateTime? Date { get; set; }

        /// <summary>Valuta u kojoj je trošak evidentiran.</summary>
        /// <example>EUR</example>
        public string? Currency { get; set; }

        /// <summary>Kategorija troška.</summary>
        /// <example>Hrana</example>
        public string? Category { get; set; }

        /// <summary>Iznos troška preračunat u valutu putovanja.</summary>
        /// <example>2900.00</example>
        public decimal? AmountInTripCurrency { get; set; }
    }
}