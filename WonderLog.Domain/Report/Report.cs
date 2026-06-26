using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WonderLog.Domain
{
    public enum ReportedContentType
    {
        Trip,
        Comment
    }

    public enum ReportStatus
    {
        Pending,
        Approved,   // "Odobri" = prijava odbačena, sadržaj ostaje
        Removed     // "Ukloni" = sadržaj uklonjen
    }

    public class Report
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; }

        public ReportedContentType ContentType { get; set; }

        [BsonRepresentation(BsonType.String)]
        public Guid ContentId { get; set; }  // TripId ili CommentId, zavisno od ContentType

        [BsonRepresentation(BsonType.String)]
        public Guid ReportedByAccountId { get; set; }  // ko je prijavio

        public string? Reason { get; set; }  // "Spam / lažan sadržaj", "Govor mržnje"...

        public ReportStatus Status { get; set; } = ReportStatus.Pending;
    }
}