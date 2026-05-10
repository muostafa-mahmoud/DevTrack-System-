using System.Collections.Generic;

namespace DevTrackSystem.Models
{
    public class Roadmap
    {
        public int Id { get; set; }
        public int TrackId { get; set; }

        public virtual Track Track { get; set; }

        public virtual ICollection<TrackPhase> Phases { get; set; } = new List<TrackPhase>();
        public virtual ICollection<DevProject> Projects { get; set; } = new List<DevProject>();
    }
}