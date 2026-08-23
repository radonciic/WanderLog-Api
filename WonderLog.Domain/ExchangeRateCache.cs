using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Domain
{
    public class ExchangeRateCache
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; }
        public string? FromCurrency { get; set; }
        public string? ToCurrency { get; set; }
        public DateTime Date { get; set; } 
        public decimal Rate { get; set; }
    }
}
