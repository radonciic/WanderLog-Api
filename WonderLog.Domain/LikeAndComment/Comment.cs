using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Domain
{
    public class Comment
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; }

        [BsonRepresentation(BsonType.String)]
        public Guid AccountId { get; set; }
        public Account? LikedBy { get; set; }

        [BsonRepresentation(BsonType.String)]
        public Guid TripId { get; set; }
        public Trip? TripPost { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? CommentText { get; set; }
    }
}
