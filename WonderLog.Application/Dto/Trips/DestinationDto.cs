using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application.Dto
{
    public class DestinationDto
    {
        public Guid Id { get; set; }
        public TripDto? Trip { get; set; }
        public Guid TripId { get; set; }
        public int Order { get; set; }
        public string? Name { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<ItineraryDto>? ItineraryItems { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }
}
