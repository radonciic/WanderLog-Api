using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Domain
{
    public class Trip
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; }
        public string? Title { get; set; }   
        public string? Category { get; set; }
        public string? Currency { get; set; }
        public decimal? PlannedBudget { get; set; }
        public string? Status { get; set; }
        public bool? IsPublic { get; set; } = false;
        // public string? CoverPhotoUrl { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        [BsonRepresentation(BsonType.String)]
        public Guid AccountId { get; set; }
        public Account? Account { get; set; } 
        

    }
}
