using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Domain
{
    public class Expenses
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; }

        [BsonRepresentation(BsonType.String)]
        public Guid TripId { get; set; }

        [BsonRepresentation(BsonType.String)]
        public Guid? DailyEntryId { get; set; }

        [BsonRepresentation(BsonType.String)]
        public Guid? DestinationId { get; set; }

        public Trip? Trip { get; set; }
        public decimal? Amount { get; set; }
        public string? Description { get; set; }
        public DateTime? Date { get; set; }
        public string? Currency { get; set; }
        public string? Category { get; set; }
        public decimal? AmountInTripCurrency { get; set; }
        public decimal? ExchangeRate { get; set; }
    }
}
