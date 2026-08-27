using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Application.Dto
{
    public class TripDto
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public string? AccountEmail { get; set; }
        public string? Title { get; set; }
        public string? Category { get; set; }
        public string? Currency { get; set; }
        public decimal? PlannedBudget { get; set; }
        public string? Status { get; set; }
        public bool IsPublic { get; set; } = false;
        public List<DestinationDto>? Destinations { get; set; }
        //   public string? CoverPhotoUrl { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }  
      //  public DateTime? CreatedAt { get; set; }
      //  public DateTime? UpdatedAt { get; set; }
     
    }
}
