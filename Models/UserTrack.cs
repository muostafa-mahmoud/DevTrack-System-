namespace DevTrackSystem.Models
{
    public class UserTrack
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int TrackId { get; set; }
        public int MatchScore { get; set; }

        public virtual ApplicationUser User { get; set; }
        public virtual Track Track { get; set; }
    }
}
