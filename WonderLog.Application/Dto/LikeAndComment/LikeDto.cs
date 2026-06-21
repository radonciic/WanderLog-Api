namespace WonderLog.Application
{
    public class LikeDto
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public Guid? TripId { get; set; }
        public DateTime? CreatedAt { get; set; } = DateTime.Now;
    }
}
