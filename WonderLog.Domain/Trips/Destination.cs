using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Domain
{
    public class Destination
    {

        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; } 
        public int Order { get; set; } 
        public string? Name { get; set; }
        public string? Country { get; set; } 
        public string? City { get; set; }   
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude {get; set; }
         
        [BsonRepresentation(BsonType.String)]
        public Guid? TripId { get; set; } 
        public Trip? Trip { get; set; } //navigaciona svojstva, da bi mogli da pristupimo informacijama o putovanju iz destinacije i obrnuto

    }
}
