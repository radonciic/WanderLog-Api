using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class LikeCreateOrUpdateDto
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }   
        public Guid? TripId { get; set; }      
        public DateTime? CreatedAt { get; set; } = DateTime.Now;
    }
}
