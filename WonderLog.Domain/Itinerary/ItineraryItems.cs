using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Domain
{
    public class ItineraryItems
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; }
        public Destination? Destination { get; set; }
        [BsonRepresentation(BsonType.String)]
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
