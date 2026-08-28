using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Application.Dto.Trips
{
    public class TripFeedDto
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public Guid AccountId { get; set; }
        public string? AccountFirstName { get; set; }
        public string? AccountLastName { get; set; }
        public string? Currency { get; set; }
        public List<DestinationDto>? Destinations { get; set; }
        public List<LikeDto>? Likes { get; set; }
        public List<CommentDto>? Comments { get; set; }
        public List<string>? CoverPhotoUrls { get; set; }
    }
}
