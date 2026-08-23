using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Application
{
    public class CommentDto
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public Guid? TripId { get; set; }
        public DateTime? CreatedAt { get; set; } = DateTime.Now;
        public string? CommentText { get; set; }
        public string? AccountFirstName { get; set; }
        public string? AccountLastName { get; set; }
    }
}
