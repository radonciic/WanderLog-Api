using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace WonderLog.Application.Dto
{
    /// <summary>
    /// Podaci za kreiranje ili ažuriranje destinacije unutar putovanja.
    /// </summary>
    public class DestinationCreateOrUpdateDto
    {
        /// <summary>ID destinacije (prazan Guid pri kreiranju).</summary>
        public Guid Id { get; set; }

        /// <summary>ID putovanja kojem destinacija pripada.</summary>
        public Guid TripId { get; set; }

        /// <summary>Redosled destinacije unutar putovanja.</summary>
        /// <example>1</example>
        public int Order { get; set; }

        /// <summary>Naziv destinacije.</summary>
        /// <example>Santorini</example>
        public string? Name { get; set; }

        /// <summary>Država u kojoj se destinacija nalazi.</summary>
        /// <example>Grčka</example>
        public string? Country { get; set; }

        /// <summary>Grad destinacije.</summary>
        /// <example>Fira</example>
        public string? City { get; set; }

        /// <summary>Datum dolaska na destinaciju.</summary>
        /// <example>2026-08-15</example>
        public DateTime? StartDate { get; set; }

        /// <summary>Datum odlaska sa destinacije.</summary>
        /// <example>2026-08-18</example>
        public DateTime? EndDate { get; set; }
    }
}