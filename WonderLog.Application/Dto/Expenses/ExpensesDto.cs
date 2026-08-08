using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Application.Dto;

namespace WonderLog.Application
{
    public class ExpensesDto
    {
        public Guid Id { get; set; }
        public Guid TripId { get; set; }
        public TripDto? Trip { get; set; }
        public Guid? DailyEntryId { get; set; }
        public Guid? DestinationId { get; set; }
        public decimal? Amount { get; set; }
        public string? Description { get; set; }
        public DateTime? Date { get; set; } 
        public string? Currency { get; set; }
        public string? Category { get; set; }
        public decimal? AmountInTripCurrency { get; set; }
    }
}
