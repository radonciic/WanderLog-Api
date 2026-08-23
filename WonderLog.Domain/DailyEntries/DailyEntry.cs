using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Domain
{
    public class DailyEntry
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; }

        [BsonRepresentation(BsonType.String)]
        public Guid? TripId { get; set; }
        public Trip? Trip { get; set; }
        public string? Title { get; set; }
        public string? Text { get; set; }
        public string? Mood { get; set; }
        public string? Weather { get; set; }
        public decimal? TotalCost { get; set; }
        public bool IsPublic { get; set; } = false;
        public DateTime? Date { get; set; }
        public List<string>? Tags { get; set; }
        public List<DailyEntryPhoto>? Photos { get; set; }
    }
}
