using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application.Dto
{
    public class ItineraryDto
    {
        public Guid Id { get; set; }
        public DestinationDto? Destination { get; set; }
        public Guid? DestinationId { get; set; }
        public string? Type { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? DurationTime { get; set; } // da se razjasni
        public decimal? EstimatedCost { get; set; }
        public string? Location { get; set; } // dal 
        public string? Notes { get; set; }
        public string? Url { get; set; }
        public string? ReservationNum { get; set; }
    }
}
