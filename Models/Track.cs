using System.Collections.Generic;

namespace DevTrackSystem.Models
{
    public class Track
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public virtual ICollection<UserTrack> UserTracks { get; set; } = new List<UserTrack>();
        public virtual Roadmap Roadmap { get; set; }
    }
}