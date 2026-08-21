using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace WonderLog.Application.Dto
{
    public class DailyEntryDto
    {
        public Guid Id { get; set; }
        public Guid TripId { get; set; }   
        public TripDto? Trip { get; set; }
        public string? Title { get; set; }
        public string? Text { get; set; }
        public string? Mood { get; set; }
        public string? Weather { get; set; }
        public decimal? TotalCost { get; set; }
        public bool IsPublic { get; set; } = false;
        public DateTime? Date { get; set; }
        public List<string>? Tags { get; set; }

        public List<DailyEntryPhotoDto>? Photos { get; set; }
    }
}
